using System;
using System.Linq;
using System.Numerics;
using System.Text;
using Xunit;

namespace SabreTools.IO.Extensions.Test
{
    public class ByteArrayWriterExtensionsTests
    {
        /// <summary>
        /// Test pattern from 0x00-0x0F
        /// </summary>
        private static readonly byte[] _bytes =
        [
            0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
            0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
        ];

        /// <summary>
        /// Represents the decimal value 0.0123456789
        /// </summary>
        private static readonly byte[] _decimalBytes =
        [
            0x15, 0xCD, 0x5B, 0x07, 0x00, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x00,
        ];

        /// <summary>
        /// Test pattern for big-endian GUID created from <see cref="_bytes"/>
        /// </summary>
        private static readonly byte[] _guidBigEndianbytes =
        [
            0x03, 0x02, 0x01, 0x00, 0x05, 0x04, 0x07, 0x06,
            0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
        ];

        [Fact]
        public void WriteByteTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(1)];
            bool write = buffer.Write(ref offset, (byte)0x00);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteBytesTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.Write(ref offset, [0x00, 0x01, 0x02, 0x03]);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteBytesBigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteBigEndian(ref offset, [0x03, 0x02, 0x01, 0x00]);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteSByteTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(1)];
            bool write = buffer.Write(ref offset, (sbyte)0x00);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteCharTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(1)];
            bool write = buffer.Write(ref offset, '\0');
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteCharEncodingTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [0x00, 0x00];
            bool write = buffer.Write(ref offset, '\0', Encoding.Unicode);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt16Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.Write(ref offset, (short)0x0100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt16BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.WriteBigEndian(ref offset, (short)0x0001);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt16LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.WriteLittleEndian(ref offset, (short)0x0100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt16Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.Write(ref offset, (ushort)0x0100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt16BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.WriteBigEndian(ref offset, (ushort)0x0001);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt16LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.WriteLittleEndian(ref offset, (ushort)0x0100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteHalfTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.Write(ref offset, BitConverter.Int16BitsToHalf(0x0100));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteHalfBigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.WriteBigEndian(ref offset, BitConverter.Int16BitsToHalf(0x0001));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteHalfLittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];
            bool write = buffer.WriteLittleEndian(ref offset, BitConverter.Int16BitsToHalf(0x0100));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt32Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.Write(ref offset, 0x03020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt32BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteBigEndian(ref offset, 0x00010203);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt32LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteLittleEndian(ref offset, 0x03020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt32Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.Write(ref offset, (uint)0x03020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt32BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteBigEndian(ref offset, (uint)0x00010203);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt32LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteLittleEndian(ref offset, (uint)0x03020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteSingleTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.Write(ref offset, BitConverter.Int32BitsToSingle(0x03020100));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteSingleBigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteBigEndian(ref offset, BitConverter.Int32BitsToSingle(0x00010203));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteSingleLittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];
            bool write = buffer.WriteLittleEndian(ref offset, BitConverter.Int32BitsToSingle(0x03020100));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt64Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.Write(ref offset, 0x0706050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt64BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.WriteBigEndian(ref offset, 0x0001020304050607);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt64LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.WriteLittleEndian(ref offset, 0x0706050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt64Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.Write(ref offset, (ulong)0x0706050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt64BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.WriteBigEndian(ref offset, (ulong)0x0001020304050607);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt64LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.WriteLittleEndian(ref offset, (ulong)0x0706050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteDoubleTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.Write(ref offset, BitConverter.Int64BitsToDouble(0x0706050403020100));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteDoubleBigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.WriteBigEndian(ref offset, BitConverter.Int64BitsToDouble(0x0001020304050607));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteDoubleLittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];
            bool write = buffer.WriteLittleEndian(ref offset, BitConverter.Int64BitsToDouble(0x0706050403020100));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteGuidTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.Write(ref offset, new Guid(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteGuidBigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _guidBigEndianbytes.Take(16)];
            bool write = buffer.WriteBigEndian(ref offset, new Guid(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteGuidLittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.WriteLittleEndian(ref offset, new Guid(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt128Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.Write(ref offset, (Int128)new BigInteger(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt128BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.WriteBigEndian(ref offset, (Int128)new BigInteger(Enumerable.Reverse(_bytes).ToArray()));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt128LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.WriteLittleEndian(ref offset, (Int128)new BigInteger(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt128Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.Write(ref offset, (UInt128)new BigInteger(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt128BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.WriteBigEndian(ref offset, (UInt128)new BigInteger(Enumerable.Reverse(_bytes).ToArray()));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt128LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];
            bool write = buffer.WriteLittleEndian(ref offset, (UInt128)new BigInteger(_bytes));
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteDecimalTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _decimalBytes.Take(16)];
            bool write = buffer.Write(ref offset, 0.0123456789M);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteDecimalBigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _decimalBytes.Take(16).Reverse()];
            bool write = buffer.WriteBigEndian(ref offset, 0.0123456789M);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteDecimalLittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _decimalBytes.Take(16)];
            bool write = buffer.WriteLittleEndian(ref offset, 0.0123456789M);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteNullTerminatedAnsiStringTest()
        {
            int offset = 0;
            byte[] buffer = new byte[4];
            byte[] expected = [0x41, 0x42, 0x43, 0x00];

            bool write = buffer.WriteNullTerminatedAnsiString(ref offset, "ABC");
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteNullTerminatedUTF8StringTest()
        {
            int offset = 0;
            byte[] buffer = new byte[4];
            byte[] expected = [0x41, 0x42, 0x43, 0x00];

            bool write = buffer.WriteNullTerminatedUTF8String(ref offset, "ABC");
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteNullTerminatedUnicodeStringTest()
        {
            int offset = 0;
            byte[] buffer = new byte[8];
            byte[] expected = [0x41, 0x00, 0x42, 0x00, 0x43, 0x00, 0x00];

            bool write = buffer.WriteNullTerminatedUnicodeString(ref offset, "ABC");
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteNullTerminatedUTF32StringTest()
        {
            int offset = 0;
            byte[] buffer = new byte[16];
            byte[] expected = [0x41, 0x00, 0x00, 0x00, 0x42, 0x00, 0x00, 0x00, 0x43, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00];

            bool write = buffer.WriteNullTerminatedUTF32String(ref offset, "ABC");
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WritePrefixedAnsiStringTest()
        {
            int offset = 0;
            byte[] buffer = new byte[4];
            byte[] expected = [0x03, 0x41, 0x42, 0x43];

            bool write = buffer.WritePrefixedAnsiString(ref offset, "ABC");
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WritePrefixedUnicodeStringTest()
        {
            int offset = 0;
            byte[] buffer = new byte[8];
            byte[] expected = [0x03, 0x00, 0x41, 0x00, 0x42, 0x00, 0x43, 0x00];

            bool write = buffer.WritePrefixedUnicodeString(ref offset, "ABC");
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        /// <summary>
        /// Validate that a set of actual bytes matches the expected bytes
        /// </summary>
        private static void ValidateBytes(byte[] expected, byte[] actual)
        {
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], actual[i]);
            }
        }
    }
}
