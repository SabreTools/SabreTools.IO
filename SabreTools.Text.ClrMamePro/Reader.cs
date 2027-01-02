using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace SabreTools.Text.ClrMamePro
{
    public class Reader : IDisposable
    {
        #region Constants

        /// <summary>
        /// Regex matching a header
        /// </summary>
        public static readonly Regex HeaderPatternCMP = new(@"(^.*?) \($", RegexOptions.Compiled);

        /// <summary>
        /// Regex matching an internal line
        /// </summary>
        public static readonly Regex InternalPatternCMP = new(@"(^\S*?) (\(.+\))$", RegexOptions.Compiled);

        /// <summary>
        /// Regex matching an attribute
        /// </summary>
        public static readonly Regex InternalPatternAttributesCMP = new(@"[^\s""]+|""[^""]*""", RegexOptions.Compiled);
        //public static readonly Regex InternalPatternAttributesCMP = new(@"([^\s]*""[^""]+""[^\s]*)|[^""]?\w+[^""]?", RegexOptions.Compiled);

        /// <summary>
        /// Regex matching an item
        /// </summary>
        public static readonly Regex ItemPatternCMP = new(@"^\s*(\S*?) (.*)", RegexOptions.Compiled);

        /// <summary>
        /// Regex matching an ending
        /// </summary>
        public static readonly Regex EndPatternCMP = new(@"^\s*\)\s*$", RegexOptions.Compiled);

        #endregion

        #region Fields

        /// <summary>
        /// Contents of the current line, unprocessed
        /// </summary>
        public string? CurrentLine { get; private set; } = string.Empty;

        /// <summary>
        /// Get the current line number
        /// </summary>
        public long LineNumber { get; private set; } = 0;

        /// <summary>
        /// Get if at end of stream
        /// </summary>
        public bool EndOfStream => _reader.EndOfStream;

        /// <summary>
        /// Contents of the currently read line as an internal item
        /// </summary>
        public Dictionary<string, string>? Internal { get; private set; } = [];

        /// <summary>
        /// Current internal item name
        /// </summary>
        public string? InternalName { get; private set; }

        /// <summary>
        /// Get if we should be making DosCenter exceptions
        /// </summary>
        public bool DosCenter { get; set; } = false;

        /// <summary>
        /// Get if quotes should surround attribute values
        /// </summary>
        /// <remarks>
        /// If this is disabled, then a special bit of code will be
        /// invoked to deal with unquoted, multi-part names. This can
        /// backfire in a lot of circumstances, so don't disable this
        /// unless you know what you're doing
        /// </remarks>
        public bool Quotes { get; set; } = true;

        /// <summary>
        /// Current row type
        /// </summary>
        public CmpRowType RowType { get; private set; } = CmpRowType.None;

        /// <summary>
        /// Contents of the currently read line as a standalone item
        /// </summary>
        public KeyValuePair<string, string>? Standalone { get; private set; } = null;

        /// <summary>
        /// Current top-level being read
        /// </summary>
        public string? TopLevel { get; private set; } = string.Empty;

        #endregion

        #region Private Properties

        /// <summary>
        /// Internal stream reader
        /// </summary>
        private readonly StreamReader _reader;

        #endregion

        #region Constructors

        /// <summary>
        /// Constructor for reading from a file
        /// </summary>
        public Reader(string filename)
        {
            _reader = new StreamReader(filename);
        }

        /// <summary>
        /// Constructor for reading from a stream and encoding
        /// </summary>
        public Reader(Stream stream, Encoding encoding)
        {
            _reader = new StreamReader(stream, encoding);
        }

        /// <summary>
        /// Constructor for reading from a stream reader
        /// </summary>
        public Reader(StreamReader streamReader)
        {
            _reader = streamReader;
        }

        #endregion

        /// <summary>
        /// Read the next line in the file
        /// </summary>
        public bool ReadNextLine()
        {
            if (_reader.BaseStream is null)
                return false;

            if (!_reader.BaseStream.CanRead || _reader.EndOfStream)
                return false;

            CurrentLine = _reader.ReadLine()?.Trim();
            LineNumber++;
            ProcessLine();
            return true;
        }

        /// <summary>
        /// Process the current line and extract out values
        /// </summary>
        private void ProcessLine()
        {
            if (CurrentLine is null)
                return;

            // Standalone (special case for DC dats)
            if (CurrentLine.StartsWith("Name:"))
            {
#if NETCOREAPP || NETSTANDARD2_1_OR_GREATER
                string temp = CurrentLine["Name:".Length..].Trim();
#else
                string temp = CurrentLine.Substring("Name:".Length).Trim();
#endif
                CurrentLine = $"Name: {temp}";
            }

            // Comment
            if (CurrentLine.StartsWith("#"))
            {
                Internal = null;
                InternalName = null;
                RowType = CmpRowType.Comment;
                Standalone = null;
            }

            // Top-level
            else if (HeaderPatternCMP.IsMatch(CurrentLine))
            {
                GroupCollection gc = HeaderPatternCMP.Match(CurrentLine).Groups;
                string normalizedValue = gc[1].Value.ToLowerInvariant();

                Internal = null;
                InternalName = null;
                RowType = CmpRowType.TopLevel;
                Standalone = null;
                TopLevel = normalizedValue;
            }

            // Internal
            else if (InternalPatternCMP.IsMatch(CurrentLine))
            {
                GroupCollection gc = InternalPatternCMP.Match(CurrentLine).Groups;
                string normalizedValue = gc[1].Value.ToLowerInvariant();
                string[] linegc = SplitLineAsCMP(gc[2].Value);

                Internal = [];
                for (int i = 0; i < linegc.Length; i++)
                {
                    string key = linegc[i].Replace("\"", string.Empty);
                    if (string.IsNullOrEmpty(key))
                        continue;

                    string value = string.Empty;

                    // Special case for DC-style dats, only a few known fields
                    if (DosCenter)
                    {
                        // If we have a name
                        if (key == "name")
                        {
                            while (++i < linegc.Length
                                && linegc[i] != "size"
                                && !(linegc[i] == "date" && char.IsDigit(linegc[i + 1][0]))
                                && linegc[i] != "crc")
                            {
                                value += $" {linegc[i]}";
                            }

                            value = value.Trim();
                            i--;
                        }
                        // If we have a date (split into 2 parts)
                        else if (key == "date")
                        {
                            value = $"{linegc[++i].Replace("\"", string.Empty)} {linegc[++i].Replace("\"", string.Empty)}";
                        }
                        // Default case
                        else
                        {
                            value = linegc[++i].Replace("\"", string.Empty);
                        }
                    }
                    // Special case for assumed unquoted values (only affects `name`)
                    else if (!Quotes && key == "name")
                    {
                        while (++i < linegc.Length
                                && linegc[i] != "merge"
                                && linegc[i] != "size"
                                && linegc[i] != "crc"
                                && linegc[i] != "md5"
                                && linegc[i] != "sha1")
                        {
                            value += $" {linegc[i]}";
                        }

                        value = value.Trim();
                        i--;
                    }
                    else
                    {
                        // Special cases for standalone statuses
                        if (key == "baddump" || key == "good" || key == "nodump" || key == "verified")
                        {
                            value = key;
                            key = "status";
                        }
                        // Special case for standalone sample
                        else if (normalizedValue == "sample")
                        {
                            value = key;
                            key = "name";
                        }
                        // Default case
                        else
                        {
                            value = linegc[++i].Replace("\"", string.Empty);
                        }
                    }

                    Internal[key] = value;
                    RowType = CmpRowType.Internal;
                    Standalone = null;
                }

                InternalName = normalizedValue;
            }

            // Standalone
            else if (ItemPatternCMP.IsMatch(CurrentLine))
            {
                GroupCollection gc = ItemPatternCMP.Match(CurrentLine).Groups;
                string itemval = gc[2].Value.Replace("\"", string.Empty);

                Internal = null;
                InternalName = null;
                RowType = CmpRowType.Standalone;
                Standalone = new KeyValuePair<string, string>(gc[1].Value, itemval);
            }

            // End section
            else if (EndPatternCMP.IsMatch(CurrentLine))
            {
                Internal = null;
                InternalName = null;
                RowType = CmpRowType.EndTopLevel;
                Standalone = null;
                TopLevel = null;
            }

            // Invalid (usually whitespace)
            else
            {
                Internal = null;
                InternalName = null;
                RowType = CmpRowType.None;
                Standalone = null;
            }
        }

        /// <summary>
        /// Split a line as if it were a CMP rom line
        /// </summary>
        /// <param name="s">Line to split</param>
        /// <returns>Line split</returns>
        /// <remarks>Uses code from http://stackoverflow.com/questions/554013/regular-expression-to-split-on-spaces-unless-in-quotes</remarks>
        private static string[] SplitLineAsCMP(string s)
        {
            // Get the opening and closing brace locations
            int openParenLoc = s.IndexOf('(');
            int closeParenLoc = s.LastIndexOf(')');

            // Now remove anything outside of those braces, including the braces
            s = s.Substring(openParenLoc + 1, closeParenLoc - openParenLoc - 1);
            s = s.Trim();

            // Now we get each string, divided up as cleanly as possible
            var matchList = InternalPatternAttributesCMP.Matches(s);
            var matchArr = new Match[matchList.Count];
            matchList.CopyTo(matchArr, 0);
            return Array.ConvertAll(matchArr, m => m.Groups[0].Value);
        }

        #region IDisposable Implementation

        /// <summary>
        /// Dispose of the underlying reader
        /// </summary>
        public void Dispose()
        {
            _reader.Dispose();
        }

        #endregion
    }
}
