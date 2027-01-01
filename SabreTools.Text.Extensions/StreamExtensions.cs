using System.Collections.Generic;
using System.IO;
using SabreTools.IO.Extensions;

namespace SabreTools.Text.Extensions
{
    public static class StreamExtensions
    {
        /// <summary>
        /// Read string data from a Stream
        /// </summary>
        /// <param name="charLimit">Number of characters needed to be a valid string, default 5</param>
        /// <param name="position">Position in the source to read from</param>
        /// <param name="length">Length of the requested data</param>
        /// <returns>String list containing the requested data, null on error</returns>
#if NET5_0_OR_GREATER
        /// <remarks>This reads both Latin1 and UTF-16 strings from the input data</remarks>
#else
        /// <remarks>This reads both ASCII and UTF-16 strings from the input data</remarks>
#endif
        public static List<string>? ReadStringsFrom(this Stream? input, int position, int length, int charLimit = 5)
        {
            // Read the data as a byte array first
            byte[]? data = input.ReadFrom(position, length, retainPosition: true);
            if (data is null)
                return null;

            return data.ReadStringsFrom(charLimit);
        }
    }
}
