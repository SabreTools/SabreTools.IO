using System;
using System.Text;
using SabreTools.Text.Extensions;

namespace SabreTools.Numerics.Extensions
{
    public static class StringBuilderExtensions
    {
        /// <summary>
        /// Append a line containing a potentially both-endian Int8 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothInt8? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian UInt8 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothUInt8? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian Int16 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothInt16? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian UInt16 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothUInt16? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a Int24 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, Int24? value, string prefixString)
        {
            string hexValue = value is null ? string.Empty : $"{(int)value:X8}".Substring(2, 6);
            string valueString = value is null ? "[NULL]" : $"{(int)value} (0x{hexValue})";
            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a UInt24 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, UInt24? value, string prefixString)
        {
            string hexValue = value is null ? string.Empty : $"{(uint)value:X8}".Substring(2, 6);
            string valueString = value is null ? "[NULL]" : $"{(uint)value} (0x{hexValue})";
            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian Int32 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothInt32? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian UInt32 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothUInt32? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a Int48 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, Int48? value, string prefixString)
        {
            string hexValue = value is null ? string.Empty : $"{(long)value:X16}".Substring(4, 12);
            string valueString = value is null ? "[NULL]" : $"{(long)value} (0x{hexValue})";
            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a UInt48 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, UInt48? value, string prefixString)
        {
            string hexValue = value is null ? string.Empty : $"{(ulong)value:X16}".Substring(4, 12);
            string valueString = value is null ? "[NULL]" : $"{(ulong)value} (0x{hexValue})";
            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian Int64 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothInt64? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a potentially both-endian UInt64 to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLineBothEndian(this StringBuilder sb, BothUInt64? value, string prefixString)
        {
            if (value is null)
                return sb.AppendLine($"{prefixString}: [NULL]");

            if (value.IsValid)
                return sb.AppendLine(value, prefixString);

            sb = sb.AppendLine(value.LittleEndian, $"{prefixString} (Little-Endian)");
            return sb.AppendLine(value.BigEndian, $"{prefixString} (Big-Endian)");
        }

        /// <summary>
        /// Append a line containing a Int24[] value to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, Int24[]? value, string prefixString)
        {
            string valueString = "[NULL]";
            if (value is not null)
            {
                var valueArr = Array.ConvertAll(value, i => i.ToString());
                valueString = string.Join(", ", valueArr);
            }

            if (valueString.Length == 0)
                return sb.AppendLine($"{prefixString}: [EMPTY]");

            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a UInt24[] value to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, UInt24[]? value, string prefixString)
        {
            string valueString = "[NULL]";
            if (value is not null)
            {
                var valueArr = Array.ConvertAll(value, u => u.ToString());
                valueString = string.Join(", ", valueArr);
            }

            if (valueString.Length == 0)
                return sb.AppendLine($"{prefixString}: [EMPTY]");

            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a Int48[] value to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, Int48[]? value, string prefixString)
        {
            string valueString = "[NULL]";
            if (value is not null)
            {
                var valueArr = Array.ConvertAll(value, l => l.ToString());
                valueString = string.Join(", ", valueArr);
            }

            if (valueString.Length == 0)
                return sb.AppendLine($"{prefixString}: [EMPTY]");

            return sb.AppendLine($"{prefixString}: {valueString}");
        }

        /// <summary>
        /// Append a line containing a UInt48[] value to a StringBuilder
        /// </summary>
        public static StringBuilder AppendLine(this StringBuilder sb, UInt48[]? value, string prefixString)
        {
            string valueString = "[NULL]";
            if (value is not null)
            {
                var valueArr = Array.ConvertAll(value, u => u.ToString());
                valueString = string.Join(", ", valueArr);
            }

            if (valueString.Length == 0)
                return sb.AppendLine($"{prefixString}: [EMPTY]");

            return sb.AppendLine($"{prefixString}: {valueString}");
        }
    }
}
