using System.IO;
using System.Linq;
using Xunit;

namespace SabreTools.Numerics.Extensions.Test
{
    public class StreamWriterExtensionsTests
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
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(2)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadByteBothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteSByteBothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(2)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadSByteBothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt16BothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(4)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadInt16BothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt16BothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(4)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadUInt16BothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt24Test()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(3)];
            bool write = stream.Write((Int24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt24BigEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(3)];
            bool write = stream.WriteBigEndian((Int24)0x000102);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt24LittleEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(3)];
            bool write = stream.WriteLittleEndian((Int24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt24Test()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(3)];
            bool write = stream.Write((UInt24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt24BigEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(3)];
            bool write = stream.WriteBigEndian((UInt24)0x000102);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt24LittleEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(3)];
            bool write = stream.WriteLittleEndian((UInt24)0x020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt32BothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(8)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadInt32BothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt32BothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(8)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadUInt32BothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt48Test()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(6)];
            bool write = stream.Write((Int48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt48BigEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(6)];
            bool write = stream.WriteBigEndian((Int48)0x000102030405);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt48LittleEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(6)];
            bool write = stream.WriteLittleEndian((Int48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt48Test()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(6)];
            bool write = stream.Write((UInt48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt48BigEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(6)];
            bool write = stream.WriteBigEndian((UInt48)0x000102030405);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt48LittleEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(6)];
            bool write = stream.WriteLittleEndian((UInt48)0x050403020100);
            Assert.True(write);
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteInt64BothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(16)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadInt64BothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
        }

        [Fact]
        public void WriteUInt64BothEndianTest()
        {
            var stream = new MemoryStream(new byte[16], 0, 16, true, true);
            byte[] expected = [.. _bytes.Take(16)];

            int offset = 0;
            stream.WriteBothEndian(_bytes.ReadUInt64BothEndian(ref offset));
            ValidateBytes(expected, stream.GetBuffer());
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
