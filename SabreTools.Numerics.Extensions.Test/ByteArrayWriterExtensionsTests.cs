using System.Linq;
using Xunit;

namespace SabreTools.Numerics.Extensions.Test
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

        [Fact]
        public void WriteByteBothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadByteBothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteSByteBothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(2)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadSByteBothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt16BothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadInt16BothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt16BothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(4)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadUInt16BothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt24Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(3)];
            bool write = buffer.Write(ref offset, (Int24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt24BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(3)];
            bool write = buffer.WriteBigEndian(ref offset, (Int24)0x000102);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt24LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(3)];
            bool write = buffer.WriteLittleEndian(ref offset, (Int24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt24Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(3)];
            bool write = buffer.Write(ref offset, (UInt24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt24BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(3)];
            bool write = buffer.WriteBigEndian(ref offset, (UInt24)0x000102);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt24LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(3)];
            bool write = buffer.WriteLittleEndian(ref offset, (UInt24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt32BothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadInt32BothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt32BothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(8)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadUInt32BothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt48Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(6)];
            bool write = buffer.Write(ref offset, (Int48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt48BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(6)];
            bool write = buffer.WriteBigEndian(ref offset, (Int48)0x000102030405);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt48LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(6)];
            bool write = buffer.WriteLittleEndian(ref offset, (Int48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt48Test()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(6)];
            bool write = buffer.Write(ref offset, (UInt48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt48BigEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(6)];
            bool write = buffer.WriteBigEndian(ref offset, (UInt48)0x000102030405);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt48LittleEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(6)];
            bool write = buffer.WriteLittleEndian(ref offset, (UInt48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteInt64BothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadInt64BothEndian(ref readOffset));
            ValidateBytes(expected, buffer);
        }

        [Fact]
        public void WriteUInt64BothEndianTest()
        {
            byte[] buffer = new byte[16];
            int offset = 0;
            byte[] expected = [.. _bytes.Take(16)];

            int readOffset = 0;
            buffer.WriteBothEndian(ref offset, _bytes.ReadUInt64BothEndian(ref readOffset));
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
