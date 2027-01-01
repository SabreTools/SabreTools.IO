using System.IO;
using Xunit;

namespace SabreTools.Numerics.Extensions.Test
{
    public class StreamReaderExtensionsTests
    {
        /// <summary>
        /// Test pattern from 0x00-0x0F
        /// </summary>
        private static readonly byte[] _bytes =
        [
            0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
            0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
        ];

        #region Exact Read

        [Fact]
        public void ReadByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt8 read = stream.ReadByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
        }

        [Fact]
        public void ReadSByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt8 read = stream.ReadSByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
        }

        [Fact]
        public void ReadInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt16 read = stream.ReadInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadUInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt16 read = stream.ReadUInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt16 read = stream.ReadWORDBothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            Int24 read = stream.ReadInt24();
            Assert.Equal(0x020100, (int)read);
        }

        [Fact]
        public void ReadInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int24 read = stream.ReadInt24BigEndian();
            Assert.Equal(0x000102, (int)read);
        }

        [Fact]
        public void ReadInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int24 read = stream.ReadInt24LittleEndian();
            Assert.Equal(0x020100, (int)read);
        }

        [Fact]
        public void ReadUInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            UInt24 read = stream.ReadUInt24();
            Assert.Equal((uint)0x020100, (uint)read);
        }

        [Fact]
        public void ReadUInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt24 read = stream.ReadUInt24BigEndian();
            Assert.Equal((uint)0x000102, (uint)read);
        }

        [Fact]
        public void ReadUInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt24 read = stream.ReadUInt24LittleEndian();
            Assert.Equal((uint)0x020100, (uint)read);
        }

        [Fact]
        public void ReadInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt32 read = stream.ReadInt32BothEndian();
            Assert.Equal(0x03020100, read.LittleEndian);
            Assert.Equal(0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadUInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt32 read = stream.ReadUInt32BothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadDWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt32 read = stream.ReadDWORDBothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadInt48Test()
        {
            MemoryStream? stream = new MemoryStream(_bytes);
            Int48 read = stream.ReadInt48();
            Assert.Equal(0x050403020100, (long)read);
        }

        [Fact]
        public void ReadInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int48 read = stream.ReadInt48BigEndian();
            Assert.Equal(0x000102030405, (long)read);
        }

        [Fact]
        public void ReadInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int48 read = stream.ReadInt48LittleEndian();
            Assert.Equal(0x050403020100, (long)read);
        }

        [Fact]
        public void ReadUInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            UInt48 read = stream.ReadUInt48();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
        }

        [Fact]
        public void ReadUInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt48 read = stream.ReadUInt48BigEndian();
            Assert.Equal((ulong)0x000102030405, (ulong)read);
        }

        [Fact]
        public void ReadUInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt48 read = stream.ReadUInt48LittleEndian();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
        }

        [Fact]
        public void ReadInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt64 read = stream.ReadInt64BothEndian();
            Assert.Equal(0x0706050403020100, read.LittleEndian);
            Assert.Equal(0x08090A0B0C0D0E0F, read.BigEndian);
        }

        [Fact]
        public void ReadUInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt64 read = stream.ReadUInt64BothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
        }

        [Fact]
        public void ReadQWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt64 read = stream.ReadQWORDBothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
        }

        #endregion

        #region Peek Read

        [Fact]
        public void PeekByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt8 read = stream.PeekByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekSByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt8 read = stream.PeekSByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt16 read = stream.PeekInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt16 read = stream.PeekUInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt16 read = stream.PeekWORDBothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            Int24 read = stream.PeekInt24();
            Assert.Equal(0x020100, (int)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int24 read = stream.PeekInt24BigEndian();
            Assert.Equal(0x000102, (int)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int24 read = stream.PeekInt24LittleEndian();
            Assert.Equal(0x020100, (int)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            UInt24 read = stream.PeekUInt24();
            Assert.Equal((uint)0x020100, (uint)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt24 read = stream.PeekUInt24BigEndian();
            Assert.Equal((uint)0x000102, (uint)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt24 read = stream.PeekUInt24LittleEndian();
            Assert.Equal((uint)0x020100, (uint)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt32 read = stream.PeekInt32BothEndian();
            Assert.Equal(0x03020100, read.LittleEndian);
            Assert.Equal(0x04050607, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt32 read = stream.PeekUInt32BothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekDWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt32 read = stream.PeekDWORDBothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            Int48 read = stream.PeekInt48();
            Assert.Equal(0x050403020100, (long)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int48 read = stream.PeekInt48BigEndian();
            Assert.Equal(0x000102030405, (long)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            Int48 read = stream.PeekInt48LittleEndian();
            Assert.Equal(0x050403020100, (long)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            UInt48 read = stream.PeekUInt48();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt48 read = stream.PeekUInt48BigEndian();
            Assert.Equal((ulong)0x000102030405, (ulong)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            UInt48 read = stream.PeekUInt48LittleEndian();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothInt64 read = stream.PeekInt64BothEndian();
            Assert.Equal(0x0706050403020100, read.LittleEndian);
            Assert.Equal(0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekUInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt64 read = stream.PeekUInt64BothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        [Fact]
        public void PeekQWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            BothUInt64 read = stream.PeekQWORDBothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, stream.Position);
        }

        #endregion

        #region Try Read

        [Fact]
        public void TryReadByteBothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadByteBothEndian(out BothUInt8 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadSByteBothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadSByteBothEndian(out BothInt8 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt16BothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt16BothEndian(out BothInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt16BothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt16BothEndian(out BothUInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadWORDBothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadWORDBothEndian(out BothUInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt24Test()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt24(out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadInt24BigEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt24BigEndian(out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadInt24LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt24LittleEndian(out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadUInt24Test()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt24(out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadUInt24BigEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt24BigEndian(out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadUInt24LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt24LittleEndian(out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadInt32BothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt32BothEndian(out BothInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt32BothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt32BothEndian(out BothUInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadDWORDBothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadDWORDBothEndian(out BothUInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt48Test()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt48(out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadInt48BigEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt48BigEndian(out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadInt48LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt48LittleEndian(out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadUInt48Test()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt48(out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadUInt48BigEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt48BigEndian(out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadUInt48LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt48LittleEndian(out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadInt64BothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadInt64BothEndian(out BothInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt64BothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadUInt64BothEndian(out BothUInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadQWORDBothEndianTest()
        {
            var stream = new MemoryStream([]);
            bool actual = stream.TryReadQWORDBothEndian(out BothUInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        #endregion
    }
}
