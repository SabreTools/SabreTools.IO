using System;
using Xunit;

namespace SabreTools.Numerics.Extensions.Test
{
    public class ByteArrayReaderExtensionsTests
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
            int offset = 0;
            BothUInt8 read = _bytes.ReadByteBothEndian(ref offset);
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
        }

        [Fact]
        public void ReadSByteBothEndianTest()
        {
            int offset = 0;
            BothInt8 read = _bytes.ReadSByteBothEndian(ref offset);
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
        }

        [Fact]
        public void ReadInt16BothEndianTest()
        {
            int offset = 0;
            BothInt16 read = _bytes.ReadInt16BothEndian(ref offset);
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadUInt16BothEndianTest()
        {
            int offset = 0;
            BothUInt16 read = _bytes.ReadUInt16BothEndian(ref offset);
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadWORDBothEndianTest()
        {
            int offset = 0;
            BothUInt16 read = _bytes.ReadWORDBothEndian(ref offset);
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
        }

        [Fact]
        public void ReadInt24Test()
        {
            int offset = 0;
            Int24 read = _bytes.ReadInt24(ref offset);
            Assert.Equal(0x020100, (int)read);
        }

        [Fact]
        public void ReadInt24BigEndianTest()
        {
            int offset = 0;
            Int24 read = _bytes.ReadInt24BigEndian(ref offset);
            Assert.Equal(0x000102, (int)read);
        }

        [Fact]
        public void ReadInt24LittleEndianTest()
        {
            int offset = 0;
            Int24 read = _bytes.ReadInt24LittleEndian(ref offset);
            Assert.Equal(0x020100, (int)read);
        }

        [Fact]
        public void ReadUInt24Test()
        {
            int offset = 0;
            UInt24 read = _bytes.ReadUInt24(ref offset);
            Assert.Equal((uint)0x020100, (uint)read);
        }

        [Fact]
        public void ReadUInt24BigEndianTest()
        {
            int offset = 0;
            UInt24 read = _bytes.ReadUInt24BigEndian(ref offset);
            Assert.Equal((uint)0x000102, (uint)read);
        }

        [Fact]
        public void ReadUInt24LittleEndianTest()
        {
            int offset = 0;
            UInt24 read = _bytes.ReadUInt24LittleEndian(ref offset);
            Assert.Equal((uint)0x020100, (uint)read);
        }

        [Fact]
        public void ReadInt32Test()
        {
            int offset = 0;
            int read = _bytes.ReadInt32(ref offset);
            Assert.Equal(0x03020100, read);
        }

        [Fact]
        public void ReadInt32BothEndianTest()
        {
            int offset = 0;
            BothInt32 read = _bytes.ReadInt32BothEndian(ref offset);
            Assert.Equal(0x03020100, read.LittleEndian);
            Assert.Equal(0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadUInt32BothEndianTest()
        {
            int offset = 0;
            BothUInt32 read = _bytes.ReadUInt32BothEndian(ref offset);
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadDWORDBothEndianTest()
        {
            int offset = 0;
            BothUInt32 read = _bytes.ReadDWORDBothEndian(ref offset);
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
        }

        [Fact]
        public void ReadInt48Test()
        {
            int offset = 0;
            Int48 read = _bytes.ReadInt48(ref offset);
            Assert.Equal(0x050403020100, (long)read);
        }

        [Fact]
        public void ReadInt48BigEndianTest()
        {
            int offset = 0;
            Int48 read = _bytes.ReadInt48BigEndian(ref offset);
            Assert.Equal(0x000102030405, (long)read);
        }

        [Fact]
        public void ReadInt48LittleEndianTest()
        {
            int offset = 0;
            Int48 read = _bytes.ReadInt48LittleEndian(ref offset);
            Assert.Equal(0x050403020100, (long)read);
        }

        [Fact]
        public void ReadUInt48Test()
        {
            int offset = 0;
            UInt48 read = _bytes.ReadUInt48(ref offset);
            Assert.Equal((ulong)0x050403020100, (ulong)read);
        }

        [Fact]
        public void ReadUInt48BigEndianTest()
        {
            int offset = 0;
            UInt48 read = _bytes.ReadUInt48BigEndian(ref offset);
            Assert.Equal((ulong)0x000102030405, (ulong)read);
        }

        [Fact]
        public void ReadUInt48LittleEndianTest()
        {
            int offset = 0;
            UInt48 read = _bytes.ReadUInt48LittleEndian(ref offset);
            Assert.Equal((ulong)0x050403020100, (ulong)read);
        }

        [Fact]
        public void ReadInt64BothEndianTest()
        {
            int offset = 0;
            BothInt64 read = _bytes.ReadInt64BothEndian(ref offset);
            Assert.Equal(0x0706050403020100, read.LittleEndian);
            Assert.Equal(0x08090A0B0C0D0E0F, read.BigEndian);
        }

        [Fact]
        public void ReadUInt64BothEndianTest()
        {
            int offset = 0;
            BothUInt64 read = _bytes.ReadUInt64BothEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
        }

        [Fact]
        public void ReadQWORDBothEndianTest()
        {
            int offset = 0;
            BothUInt64 read = _bytes.ReadQWORDBothEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
        }

        #endregion

        #region Peek Read

        [Fact]
        public void PeekByteBothEndianTest()
        {
            int offset = 0;
            BothUInt8 read = _bytes.PeekByteBothEndian(ref offset);
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekSByteBothEndianTest()
        {
            int offset = 0;
            BothInt8 read = _bytes.PeekSByteBothEndian(ref offset);
            Assert.Equal(0x00, read.LittleEndian);
            Assert.Equal(0x01, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt16BothEndianTest()
        {
            int offset = 0;
            BothInt16 read = _bytes.PeekInt16BothEndian(ref offset);
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt16BothEndianTest()
        {
            int offset = 0;
            BothUInt16 read = _bytes.PeekUInt16BothEndian(ref offset);
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekWORDBothEndianTest()
        {
            int offset = 0;
            BothUInt16 read = _bytes.PeekWORDBothEndian(ref offset);
            Assert.Equal(0x0100, read.LittleEndian);
            Assert.Equal(0x0203, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt24Test()
        {
            int offset = 0;
            Int24 read = _bytes.PeekInt24(ref offset);
            Assert.Equal(0x020100, (int)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt24BigEndianTest()
        {
            int offset = 0;
            Int24 read = _bytes.PeekInt24BigEndian(ref offset);
            Assert.Equal(0x000102, (int)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt24LittleEndianTest()
        {
            int offset = 0;
            Int24 read = _bytes.PeekInt24LittleEndian(ref offset);
            Assert.Equal(0x020100, (int)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt24Test()
        {
            int offset = 0;
            UInt24 read = _bytes.PeekUInt24(ref offset);
            Assert.Equal((uint)0x020100, (uint)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt24BigEndianTest()
        {
            int offset = 0;
            UInt24 read = _bytes.PeekUInt24BigEndian(ref offset);
            Assert.Equal((uint)0x000102, (uint)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt24LittleEndianTest()
        {
            int offset = 0;
            UInt24 read = _bytes.PeekUInt24LittleEndian(ref offset);
            Assert.Equal((uint)0x020100, (uint)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt32BothEndianTest()
        {
            int offset = 0;
            BothInt32 read = _bytes.PeekInt32BothEndian(ref offset);
            Assert.Equal(0x03020100, read.LittleEndian);
            Assert.Equal(0x04050607, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt32BothEndianTest()
        {
            int offset = 0;
            BothUInt32 read = _bytes.PeekUInt32BothEndian(ref offset);
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDWORDBothEndianTest()
        {
            int offset = 0;
            BothUInt32 read = _bytes.PeekDWORDBothEndian(ref offset);
            Assert.Equal((uint)0x03020100, read.LittleEndian);
            Assert.Equal((uint)0x04050607, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt48Test()
        {
            int offset = 0;
            Int48 read = _bytes.PeekInt48(ref offset);
            Assert.Equal(0x050403020100, (long)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt48BigEndianTest()
        {
            int offset = 0;
            Int48 read = _bytes.PeekInt48BigEndian(ref offset);
            Assert.Equal(0x000102030405, (long)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt48LittleEndianTest()
        {
            int offset = 0;
            Int48 read = _bytes.PeekInt48LittleEndian(ref offset);
            Assert.Equal(0x050403020100, (long)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt48Test()
        {
            int offset = 0;
            UInt48 read = _bytes.PeekUInt48(ref offset);
            Assert.Equal((ulong)0x050403020100, (ulong)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt48BigEndianTest()
        {
            int offset = 0;
            UInt48 read = _bytes.PeekUInt48BigEndian(ref offset);
            Assert.Equal((ulong)0x000102030405, (ulong)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt48LittleEndianTest()
        {
            int offset = 0;
            UInt48 read = _bytes.PeekUInt48LittleEndian(ref offset);
            Assert.Equal((ulong)0x050403020100, (ulong)read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt64BothEndianTest()
        {
            int offset = 0;
            BothInt64 read = _bytes.PeekInt64BothEndian(ref offset);
            Assert.Equal(0x0706050403020100, read.LittleEndian);
            Assert.Equal(0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt64BothEndianTest()
        {
            int offset = 0;
            BothUInt64 read = _bytes.PeekUInt64BothEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekQWORDBothEndianTest()
        {
            int offset = 0;
            BothUInt64 read = _bytes.PeekQWORDBothEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read.LittleEndian);
            Assert.Equal((ulong)0x08090A0B0C0D0E0F, read.BigEndian);
            Assert.Equal(0, offset);
        }

        #endregion

        #region Try Read

        [Fact]
        public void TryReadByteBothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadByteBothEndian(ref offset, out BothUInt8 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadSByteBothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadSByteBothEndian(ref offset, out BothInt8 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt16BothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt16BothEndian(ref offset, out BothInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt16BothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt16BothEndian(ref offset, out BothUInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadWORDBothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadWORDBothEndian(ref offset, out BothUInt16 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt24Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt24(ref offset, out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadInt24BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt24BigEndian(ref offset, out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadInt24LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt24LittleEndian(ref offset, out Int24 read);
            Assert.False(actual);
            Assert.Equal(default, (int)read);
        }

        [Fact]
        public void TryReadUInt24Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt24(ref offset, out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadUInt24BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt24BigEndian(ref offset, out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadUInt24LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt24LittleEndian(ref offset, out UInt24 read);
            Assert.False(actual);
            Assert.Equal(default, (uint)read);
        }

        [Fact]
        public void TryReadInt32BothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt32BothEndian(ref offset, out BothInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt32BothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt32BothEndian(ref offset, out BothUInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadDWORDBothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDWORDBothEndian(ref offset, out BothUInt32 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadInt48Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt48(ref offset, out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadInt48BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt48BigEndian(ref offset, out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadInt48LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt48LittleEndian(ref offset, out Int48 read);
            Assert.False(actual);
            Assert.Equal(default, (long)read);
        }

        [Fact]
        public void TryReadUInt48Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt48(ref offset, out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadUInt48BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt48BigEndian(ref offset, out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadUInt48LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt48LittleEndian(ref offset, out UInt48 read);
            Assert.False(actual);
            Assert.Equal(default, (ulong)read);
        }

        [Fact]
        public void TryReadInt64BothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt64BothEndian(ref offset, out BothInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadUInt64BothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt64BothEndian(ref offset, out BothUInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        [Fact]
        public void TryReadQWORDBothEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadQWORDBothEndian(ref offset, out BothUInt64 read);
            Assert.False(actual);
            Assert.Equal(default, read.LittleEndian);
            Assert.Equal(default, read.BigEndian);
        }

        #endregion
    }
}
