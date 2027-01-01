using System;
using System.Text;
using Xunit;

namespace SabreTools.Numerics.Extensions.Test
{
    public class StringBuilderExtensionsTests
    {
        [Theory]
        [InlineData((sbyte)0x01, true, "Prefix: 1 (0x01)")]
        [InlineData((sbyte)0x01, false, "Prefix (Little-Endian): 1 (0x01)\nPrefix (Big-Endian): 127 (0x7F)")]
        [InlineData((sbyte)-0x01, true, "Prefix: -1 (0xFF)")]
        [InlineData((sbyte)-0x01, false, "Prefix (Little-Endian): -1 (0xFF)\nPrefix (Big-Endian): 127 (0x7F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothInt8_Formatted(sbyte? le, bool match, string expected)
        {
            BothInt8? value = le is null
                ? null
                : new BothInt8(le.Value, match ? le.Value : (sbyte)0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((byte)0x01, true, "Prefix: 1 (0x01)")]
        [InlineData((byte)0x01, false, "Prefix (Little-Endian): 1 (0x01)\nPrefix (Big-Endian): 127 (0x7F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothUInt8_Formatted(byte? le, bool match, string expected)
        {
            BothUInt8? value = le is null
                ? null
                : new BothUInt8(le.Value, match ? le.Value : (byte)0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((short)0x0001, true, "Prefix: 1 (0x0001)")]
        [InlineData((short)0x0001, false, "Prefix (Little-Endian): 1 (0x0001)\nPrefix (Big-Endian): 127 (0x007F)")]
        [InlineData((short)-0x0001, true, "Prefix: -1 (0xFFFF)")]
        [InlineData((short)-0x0001, false, "Prefix (Little-Endian): -1 (0xFFFF)\nPrefix (Big-Endian): 127 (0x007F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothInt16_Formatted(short? le, bool match, string expected)
        {
            BothInt16? value = le is null
                ? null
                : new BothInt16(le.Value, match ? le.Value : (short)0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((ushort)0x0001, true, "Prefix: 1 (0x0001)")]
        [InlineData((ushort)0x0001, false, "Prefix (Little-Endian): 1 (0x0001)\nPrefix (Big-Endian): 127 (0x007F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothUInt16_Formatted(ushort? le, bool match, string expected)
        {
            BothUInt16? value = le is null
                ? null
                : new BothUInt16(le.Value, match ? le.Value : (ushort)0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0x000001, "Prefix: 1 (0x000001)")]
        [InlineData(-0x000001, "Prefix: -1 (0xFFFFFF)")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_Int24_Formatted(int? intValue, string expected)
        {
            Int24? value = intValue is null
                ? null
                : new Int24(intValue.Value);

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((uint)0x000001, "Prefix: 1 (0x000001)")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_UInt24_Formatted(uint? intValue, string expected)
        {
            UInt24? value = intValue is null
                ? null
                : new UInt24(intValue.Value);

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0x00000001, true, "Prefix: 1 (0x00000001)")]
        [InlineData(0x00000001, false, "Prefix (Little-Endian): 1 (0x00000001)\nPrefix (Big-Endian): 127 (0x0000007F)")]
        [InlineData(-0x00000001, true, "Prefix: -1 (0xFFFFFFFF)")]
        [InlineData(-0x00000001, false, "Prefix (Little-Endian): -1 (0xFFFFFFFF)\nPrefix (Big-Endian): 127 (0x0000007F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothInt32_Formatted(int? le, bool match, string expected)
        {
            BothInt32? value = le is null
                ? null
                : new BothInt32(le.Value, match ? le.Value : 0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((uint)0x00000001, true, "Prefix: 1 (0x00000001)")]
        [InlineData((uint)0x00000001, false, "Prefix (Little-Endian): 1 (0x00000001)\nPrefix (Big-Endian): 127 (0x0000007F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothUInt32_Formatted(uint? le, bool match, string expected)
        {
            BothUInt32? value = le is null
                ? null
                : new BothUInt32(le.Value, match ? le.Value : 0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((long)0x000000000001, "Prefix: 1 (0x000000000001)")]
        [InlineData((long)-0x000000000001, "Prefix: -1 (0xFFFFFFFFFFFF)")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_Int48_Formatted(long? longValue, string expected)
        {
            Int48? value = longValue is null
                ? null
                : new Int48(longValue.Value);

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((ulong)0x000000000001, "Prefix: 1 (0x000000000001)")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_UInt48_Formatted(ulong? longValue, string expected)
        {
            UInt48? value = longValue is null
                ? null
                : new UInt48(longValue.Value);

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((long)0x0000000000000001, true, "Prefix: 1 (0x0000000000000001)")]
        [InlineData((long)0x0000000000000001, false, "Prefix (Little-Endian): 1 (0x0000000000000001)\nPrefix (Big-Endian): 127 (0x000000000000007F)")]
        [InlineData((long)-0x0000000000000001, true, "Prefix: -1 (0xFFFFFFFFFFFFFFFF)")]
        [InlineData((long)-0x0000000000000001, false, "Prefix (Little-Endian): -1 (0xFFFFFFFFFFFFFFFF)\nPrefix (Big-Endian): 127 (0x000000000000007F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothInt64_Formatted(long? le, bool match, string expected)
        {
            BothInt64? value = le is null
                ? null
                : new BothInt64(le.Value, match ? le.Value : 0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData((ulong)0x0000000000000001, true, "Prefix: 1 (0x0000000000000001)")]
        [InlineData((ulong)0x0000000000000001, false, "Prefix (Little-Endian): 1 (0x0000000000000001)\nPrefix (Big-Endian): 127 (0x000000000000007F)")]
        [InlineData(null, true, "Prefix: [NULL]")]
        [InlineData(null, false, "Prefix: [NULL]")]
        public void AppendLine_BothUInt64_Formatted(ulong? le, bool match, string expected)
        {
            BothUInt64? value = le is null
                ? null
                : new BothUInt64(le.Value, match ? le.Value : 0x7F);

            var sb = new StringBuilder();
            sb.AppendLineBothEndian(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, "Prefix: [EMPTY]")]
        [InlineData(1, "Prefix: 1, 2, 3, 4")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_Int24Array_Formatted(int? index, string expected)
        {
            Int24[]? value = index switch
            {
                null => null,
                0 => [],
                1 => [(Int24)0x000001, (Int24)0x000002, (Int24)0x000003, (Int24)0x000004],
                _ => throw new ArgumentOutOfRangeException(nameof(index)),
            };

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, "Prefix: [EMPTY]")]
        [InlineData(1, "Prefix: 1, 2, 3, 4")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_UInt24Array_Formatted(int? index, string expected)
        {
            UInt24[]? value = index switch
            {
                null => null,
                0 => [],
                1 => [(UInt24)0x000001, (UInt24)0x000002, (UInt24)0x000003, (UInt24)0x000004],
                _ => throw new ArgumentOutOfRangeException(nameof(index)),
            };

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, "Prefix: [EMPTY]")]
        [InlineData(1, "Prefix: 1, 2, 3, 4")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_Int48Array_Formatted(int? index, string expected)
        {
            Int48[]? value = index switch
            {
                null => null,
                0 => [],
                1 => [(Int48)0x000000000001, (Int48)0x000000000002, (Int48)0x000000000003, (Int48)0x000000000004],
                _ => throw new ArgumentOutOfRangeException(nameof(index)),
            };

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, "Prefix: [EMPTY]")]
        [InlineData(1, "Prefix: 1, 2, 3, 4")]
        [InlineData(null, "Prefix: [NULL]")]
        public void AppendLine_UInt48Array_Formatted(int? index, string expected)
        {
            UInt48[]? value = index switch
            {
                null => null,
                0 => [],
                1 => [(UInt48)0x000000000001, (UInt48)0x000000000002, (UInt48)0x000000000003, (UInt48)0x000000000004],
                _ => throw new ArgumentOutOfRangeException(nameof(index)),
            };

            var sb = new StringBuilder();
            sb.AppendLine(value, "Prefix");
            string actual = sb.ToString().Trim();
            Assert.Equal(expected, actual);
        }
    }
}
