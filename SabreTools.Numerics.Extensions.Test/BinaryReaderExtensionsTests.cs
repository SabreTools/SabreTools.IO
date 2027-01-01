using System.IO;
using Xunit;

namespace SabreTools.Numerics.Extensions.Test
{
    public class BinaryReaderExtensionsTests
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
            var br = new BinaryReader(stream);
            BothUInt8 read = br.ReadByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
        }

        [Fact]
        public void ReadSByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt8 read = br.ReadSByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
        }

        [Fact]
        public void ReadInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt16 read = br.ReadInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadUInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt16 read = br.ReadUInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt16 read = br.ReadWORDBothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int24 read = br.ReadInt24();
            Assert.Equal(0x020100, (int)read);
        }

        [Fact]
        public void ReadInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int24 read = br.ReadInt24BigEndian();
            Assert.Equal(0x000102, (int)read);
        }

        [Fact]
        public void ReadInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int24 read = br.ReadInt24LittleEndian();
            Assert.Equal(0x020100, (int)read);
        }

        [Fact]
        public void ReadUInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt24 read = br.ReadUInt24();
            Assert.Equal((uint)0x020100, (uint)read);
        }

        [Fact]
        public void ReadUInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt24 read = br.ReadUInt24BigEndian();
            Assert.Equal((uint)0x000102, (uint)read);
        }

        [Fact]
        public void ReadUInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt24 read = br.ReadUInt24LittleEndian();
            Assert.Equal((uint)0x020100, (uint)read);
        }

        [Fact]
        public void ReadInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt32 read = br.ReadInt32BothEndian();
            Assert.Equal(0x03020100, read.LittleEndian);
            Assert.Equal(0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadUInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt32 read = br.ReadUInt32BothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadDWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt32 read = br.ReadDWORDBothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int48 read = br.ReadInt48();
            Assert.Equal(0x050403020100, (long)read);
        }

        [Fact]
        public void ReadInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int48 read = br.ReadInt48BigEndian();
            Assert.Equal(0x000102030405, (long)read);
        }

        [Fact]
        public void ReadInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int48 read = br.ReadInt48LittleEndian();
            Assert.Equal(0x050403020100, (long)read);
        }

        [Fact]
        public void ReadUInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt48 read = br.ReadUInt48();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
        }

        [Fact]
        public void ReadUInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt48 read = br.ReadUInt48BigEndian();
            Assert.Equal((ulong)0x000102030405, (ulong)read);
        }

        [Fact]
        public void ReadUInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt48 read = br.ReadUInt48LittleEndian();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
        }

        [Fact]
        public void ReadInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt64 read = br.ReadInt64BothEndian();
            Assert.Equal(0x0706050403020100, read.LittleEndian);
            Assert.Equal(0x08090A0B0C0D0E0F, read.BigEndian);
        }

        [Fact]
        public void ReadUInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt64 read = br.ReadUInt64BothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
        }

        [Fact]
        public void ReadQWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt64 read = br.ReadQWORDBothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
        }

        #endregion

        #region Peek Read

        [Fact]
        public void PeekByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt8 read = br.PeekByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekSByteBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt8 read = br.PeekSByteBothEndian();
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt16 read = br.PeekInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt16BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt16 read = br.PeekUInt16BothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt16 read = br.PeekWORDBothEndian();
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int24 read = br.PeekInt24();
            Assert.Equal(0x020100, (int)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int24 read = br.PeekInt24BigEndian();
            Assert.Equal(0x000102, (int)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int24 read = br.PeekInt24LittleEndian();
            Assert.Equal(0x020100, (int)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt24Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt24 read = br.PeekUInt24();
            Assert.Equal((uint)0x020100, (uint)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt24BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt24 read = br.PeekUInt24BigEndian();
            Assert.Equal((uint)0x000102, (uint)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt24LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt24 read = br.PeekUInt24LittleEndian();
            Assert.Equal((uint)0x020100, (uint)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt32 read = br.PeekInt32BothEndian();
            Assert.Equal(0x03020100, read.LittleEndian);
            Assert.Equal(0x04050607, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt32BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt32 read = br.PeekUInt32BothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekDWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt32 read = br.PeekDWORDBothEndian();
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int48 read = br.PeekInt48();
            Assert.Equal(0x050403020100, (long)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int48 read = br.PeekInt48BigEndian();
            Assert.Equal(0x000102030405, (long)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            Int48 read = br.PeekInt48LittleEndian();
            Assert.Equal(0x050403020100, (long)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt48Test()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt48 read = br.PeekUInt48();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt48BigEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt48 read = br.PeekUInt48BigEndian();
            Assert.Equal((ulong)0x000102030405, (ulong)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt48LittleEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            UInt48 read = br.PeekUInt48LittleEndian();
            Assert.Equal((ulong)0x050403020100, (ulong)read);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothInt64 read = br.PeekInt64BothEndian();
            Assert.Equal(0x0706050403020100, read.LittleEndian);
            Assert.Equal(0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekUInt64BothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt64 read = br.PeekUInt64BothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        [Fact]
        public void PeekQWORDBothEndianTest()
        {
            var stream = new MemoryStream(_bytes);
            var br = new BinaryReader(stream);
            BothUInt64 read = br.PeekQWORDBothEndian();
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, br.BaseStream.Position);
        }

        #endregion

        #region Try Read

        [Fact]
        public void TryReadByteBothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadByteBothEndian(out BothUInt8 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadSByteBothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadSByteBothEndian(out BothInt8 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt16BothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt16BothEndian(out BothInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt16BothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt16BothEndian(out BothUInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadWORDBothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadWORDBothEndian(out BothUInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt24Test()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt24(out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadInt24BigEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt24BigEndian(out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadInt24LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt24LittleEndian(out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadUInt24Test()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt24(out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadUInt24BigEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt24BigEndian(out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadUInt24LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt24LittleEndian(out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadInt32BothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt32BothEndian(out BothInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt32BothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt32BothEndian(out BothUInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadDWORDBothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadDWORDBothEndian(out BothUInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt48Test()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt48(out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadInt48BigEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt48BigEndian(out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadInt48LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt48LittleEndian(out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadUInt48Test()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt48(out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadUInt48BigEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt48BigEndian(out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadUInt48LittleEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt48LittleEndian(out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadInt64BothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadInt64BothEndian(out BothInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt64BothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadUInt64BothEndian(out BothUInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadQWORDBothEndianTest()
        {
            var stream = new MemoryStream([]);
            var br = new BinaryReader(stream);
            bool actual = br.TryReadQWORDBothEndian(out BothUInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        #endregion
    }
}
