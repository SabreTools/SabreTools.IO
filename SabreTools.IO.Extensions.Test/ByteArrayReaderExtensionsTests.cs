using System;
using System.Linq;
using System.Numerics;
using System.Text;
using Xunit;

namespace SabreTools.IO.Extensions.Test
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

        #region Read Numeric

        [Fact]
        public void ReadByteTest()
        {
            int offset = 0;
            byte read = _bytes.ReadByte(ref offset);
            Assert.Equal(0x00, read);
        }

        [Fact]
        public void ReadByteValueTest()
        {
            int offset = 0;
            byte read = _bytes.ReadByteValue(ref offset);
            Assert.Equal(0x00, read);
        }

        [Fact]
        public void ReadBytesTest()
        {
            int offset = 0, length = 4;
            byte[] read = _bytes.ReadBytes(ref offset, length);
            Assert.Equal(length, read.Length);
            Assert.True(read.SequenceEqual(_bytes.Take(length)));
        }

        [Fact]
        public void ReadBytesZeroLengthAtEndTest()
        {
            int offset = _bytes.Length;
            byte[] read = _bytes.ReadBytes(ref offset, 0);
            Assert.Empty(read);
            Assert.Equal(_bytes.Length, offset);
        }

        [Fact]
        public void ReadBytesZeroLengthEmptyArrayTest()
        {
            int offset = 0;
            byte[] read = Array.Empty<byte>().ReadBytes(ref offset, 0);
            Assert.Empty(read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void ReadBytesPastEndTest()
        {
            int offset = _bytes.Length;
            Assert.Throws<ArgumentOutOfRangeException>(() => _bytes.ReadBytes(ref offset, 1));
        }

        [Fact]
        public void ReadSByteTest()
        {
            int offset = 0;
            sbyte read = _bytes.ReadSByte(ref offset);
            Assert.Equal(0x00, read);
        }

        [Fact]
        public void ReadCharTest()
        {
            int offset = 0;
            char read = _bytes.ReadChar(ref offset);
            Assert.Equal('\0', read);
        }

        [Fact]
        public void ReadInt16Test()
        {
            int offset = 0;
            short read = _bytes.ReadInt16(ref offset);
            Assert.Equal(0x0100, read);
        }

        [Fact]
        public void ReadInt16BigEndianTest()
        {
            int offset = 0;
            short read = _bytes.ReadInt16BigEndian(ref offset);
            Assert.Equal(0x0001, read);
        }

        [Fact]
        public void ReadInt16LittleEndianTest()
        {
            int offset = 0;
            short read = _bytes.ReadInt16LittleEndian(ref offset);
            Assert.Equal(0x0100, read);
        }

        [Fact]
        public void ReadUInt16Test()
        {
            int offset = 0;
            ushort read = _bytes.ReadUInt16(ref offset);
            Assert.Equal(0x0100, read);
        }

        [Fact]
        public void ReadUInt16BigEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.ReadUInt16BigEndian(ref offset);
            Assert.Equal(0x0001, read);
        }

        [Fact]
        public void ReadUInt16LittleEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.ReadUInt16LittleEndian(ref offset);
            Assert.Equal(0x0100, read);
        }

        [Fact]
        public void ReadWORDTest()
        {
            int offset = 0;
            ushort read = _bytes.ReadWORD(ref offset);
            Assert.Equal(0x0100, read);
        }

        [Fact]
        public void ReadWORDBigEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.ReadWORDBigEndian(ref offset);
            Assert.Equal(0x0001, read);
        }

        [Fact]
        public void ReadWORDLittleEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.ReadWORDLittleEndian(ref offset);
            Assert.Equal(0x0100, read);
        }

        [Fact]
        public void ReadHalfTest()
        {
            int offset = 0;
            Half expected = BitConverter.Int16BitsToHalf(0x0100);
            Half read = _bytes.ReadHalf(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadHalfBigEndianTest()
        {
            int offset = 0;
            Half expected = BitConverter.Int16BitsToHalf(0x0001);
            Half read = _bytes.ReadHalfBigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadHalfLittleEndianTest()
        {
            int offset = 0;
            Half expected = BitConverter.Int16BitsToHalf(0x0100);
            Half read = _bytes.ReadHalfLittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadInt32Test()
        {
            int offset = 0;
            int read = _bytes.ReadInt32(ref offset);
            Assert.Equal(0x03020100, read);
        }

        [Fact]
        public void ReadInt32BigEndianTest()
        {
            int offset = 0;
            int read = _bytes.ReadInt32BigEndian(ref offset);
            Assert.Equal(0x00010203, read);
        }

        [Fact]
        public void ReadInt32LittleEndianTest()
        {
            int offset = 0;
            int read = _bytes.ReadInt32LittleEndian(ref offset);
            Assert.Equal(0x03020100, read);
        }

        [Fact]
        public void ReadUInt32Test()
        {
            int offset = 0;
            uint read = _bytes.ReadUInt32(ref offset);
            Assert.Equal((uint)0x03020100, read);
        }

        [Fact]
        public void ReadUInt32BigEndianTest()
        {
            int offset = 0;
            uint read = _bytes.ReadUInt32BigEndian(ref offset);
            Assert.Equal((uint)0x00010203, read);
        }

        [Fact]
        public void ReadUInt32LittleEndianTest()
        {
            int offset = 0;
            uint read = _bytes.ReadUInt32LittleEndian(ref offset);
            Assert.Equal((uint)0x03020100, read);
        }

        [Fact]
        public void ReadDWORDTest()
        {
            int offset = 0;
            uint read = _bytes.ReadDWORD(ref offset);
            Assert.Equal((uint)0x03020100, read);
        }

        [Fact]
        public void ReadDWORDBigEndianTest()
        {
            int offset = 0;
            uint read = _bytes.ReadDWORDBigEndian(ref offset);
            Assert.Equal((uint)0x00010203, read);
        }

        [Fact]
        public void ReadDWORDLittleEndianTest()
        {
            int offset = 0;
            uint read = _bytes.ReadDWORDLittleEndian(ref offset);
            Assert.Equal((uint)0x03020100, read);
        }

        [Fact]
        public void ReadSingleTest()
        {
            int offset = 0;
            float expected = BitConverter.Int32BitsToSingle(0x03020100);
            float read = _bytes.ReadSingle(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadSingleBigEndianTest()
        {
            int offset = 0;
            float expected = BitConverter.Int32BitsToSingle(0x00010203);
            float read = _bytes.ReadSingleBigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadSingleLittleEndianTest()
        {
            int offset = 0;
            float expected = BitConverter.Int32BitsToSingle(0x03020100);
            float read = _bytes.ReadSingleLittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadInt64Test()
        {
            int offset = 0;
            long read = _bytes.ReadInt64(ref offset);
            Assert.Equal(0x0706050403020100, read);
        }

        [Fact]
        public void ReadInt64BigEndianTest()
        {
            int offset = 0;
            long read = _bytes.ReadInt64BigEndian(ref offset);
            Assert.Equal(0x0001020304050607, read);
        }

        [Fact]
        public void ReadInt64LittleEndianTest()
        {
            int offset = 0;
            long read = _bytes.ReadInt64LittleEndian(ref offset);
            Assert.Equal(0x0706050403020100, read);
        }

        [Fact]
        public void ReadUInt64Test()
        {
            int offset = 0;
            ulong read = _bytes.ReadUInt64(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
        }

        [Fact]
        public void ReadUInt64BigEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.ReadUInt64BigEndian(ref offset);
            Assert.Equal((ulong)0x0001020304050607, read);
        }

        [Fact]
        public void ReadUInt64LittleEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.ReadUInt64LittleEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
        }

        [Fact]
        public void ReadQWORDTest()
        {
            int offset = 0;
            ulong read = _bytes.ReadQWORD(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
        }

        [Fact]
        public void ReadQWORDBigEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.ReadQWORDBigEndian(ref offset);
            Assert.Equal((ulong)0x0001020304050607, read);
        }

        [Fact]
        public void ReadQWORDLittleEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.ReadQWORDLittleEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
        }

        [Fact]
        public void ReadDoubleTest()
        {
            int offset = 0;
            double expected = BitConverter.Int64BitsToDouble(0x0706050403020100);
            double read = _bytes.ReadDouble(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadDoubleBigEndianTest()
        {
            int offset = 0;
            double expected = BitConverter.Int64BitsToDouble(0x0001020304050607);
            double read = _bytes.ReadDoubleBigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadDoubleLittleEndianTest()
        {
            int offset = 0;
            double expected = BitConverter.Int64BitsToDouble(0x0706050403020100);
            double read = _bytes.ReadDoubleLittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadGuidTest()
        {
            int offset = 0;
            var expected = new Guid(_bytes);
            Guid read = _bytes.ReadGuid(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadGuidBigEndianTest()
        {
            int offset = 0;
            var expected = new Guid(_guidBigEndianbytes);
            Guid read = _bytes.ReadGuidBigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadGuidLittleEndianTest()
        {
            int offset = 0;
            var expected = new Guid(_bytes);
            Guid read = _bytes.ReadGuidLittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadInt128Test()
        {
            int offset = 0;
            var expected = (Int128)new BigInteger(_bytes);
            Int128 read = _bytes.ReadInt128(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadInt128BigEndianTest()
        {
            int offset = 0;
            var reversed = Enumerable.Reverse(_bytes).ToArray();
            var expected = (Int128)new BigInteger(reversed);
            Int128 read = _bytes.ReadInt128BigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadInt128LittleEndianTest()
        {
            int offset = 0;
            var expected = (Int128)new BigInteger(_bytes);
            Int128 read = _bytes.ReadInt128LittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadUInt128Test()
        {
            int offset = 0;
            var expected = (UInt128)new BigInteger(_bytes);
            UInt128 read = _bytes.ReadUInt128(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadUInt128BigEndianTest()
        {
            int offset = 0;
            var reversed = Enumerable.Reverse(_bytes).ToArray();
            var expected = (UInt128)new BigInteger(reversed);
            UInt128 read = _bytes.ReadUInt128BigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadUInt128LittleEndianTest()
        {
            int offset = 0;
            var expected = (UInt128)new BigInteger(_bytes);
            UInt128 read = _bytes.ReadUInt128LittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadDecimalTest()
        {
            int offset = 0;
            decimal expected = 0.0123456789M;
            decimal read = _decimalBytes.ReadDecimal(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadDecimalBigEndianTest()
        {
            int offset = 0;
            decimal expected = 0.0123456789M;
            decimal read = Enumerable.Reverse(_decimalBytes).ToArray().ReadDecimalBigEndian(ref offset);
            Assert.Equal(expected, read);
        }

        [Fact]
        public void ReadDecimalLittleEndianTest()
        {
            int offset = 0;
            decimal expected = 0.0123456789M;
            decimal read = _decimalBytes.ReadDecimalLittleEndian(ref offset);
            Assert.Equal(expected, read);
        }

        #endregion

        #region Peek Numeric

        [Fact]
        public void PeekByteTest()
        {
            int offset = 0;
            byte read = _bytes.PeekByte(ref offset);
            Assert.Equal(0x00, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekByteValueTest()
        {
            int offset = 0;
            byte read = _bytes.PeekByteValue(ref offset);
            Assert.Equal(0x00, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekBytesTest()
        {
            int offset = 0, length = 4;
            byte[] read = _bytes.PeekBytes(ref offset, length);
            Assert.Equal(length, read.Length);
            Assert.True(read.SequenceEqual(_bytes.Take(length)));
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekSByteTest()
        {
            int offset = 0;
            sbyte read = _bytes.PeekSByte(ref offset);
            Assert.Equal(0x00, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekCharTest()
        {
            int offset = 0;
            char read = _bytes.PeekChar(ref offset);
            Assert.Equal('\0', read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt16Test()
        {
            int offset = 0;
            short read = _bytes.PeekInt16(ref offset);
            Assert.Equal(0x0100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt16BigEndianTest()
        {
            int offset = 0;
            short read = _bytes.PeekInt16BigEndian(ref offset);
            Assert.Equal(0x0001, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt16LittleEndianTest()
        {
            int offset = 0;
            short read = _bytes.PeekInt16LittleEndian(ref offset);
            Assert.Equal(0x0100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt16Test()
        {
            int offset = 0;
            ushort read = _bytes.PeekUInt16(ref offset);
            Assert.Equal(0x0100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt16BigEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.PeekUInt16BigEndian(ref offset);
            Assert.Equal(0x0001, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt16LittleEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.PeekUInt16LittleEndian(ref offset);
            Assert.Equal(0x0100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekWORDTest()
        {
            int offset = 0;
            ushort read = _bytes.PeekWORD(ref offset);
            Assert.Equal(0x0100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekWORDBigEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.PeekWORDBigEndian(ref offset);
            Assert.Equal(0x0001, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekWORDLittleEndianTest()
        {
            int offset = 0;
            ushort read = _bytes.PeekWORDLittleEndian(ref offset);
            Assert.Equal(0x0100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekHalfTest()
        {
            int offset = 0;
            Half expected = BitConverter.Int16BitsToHalf(0x0100);
            Half read = _bytes.PeekHalf(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekHalfBigEndianTest()
        {
            int offset = 0;
            Half expected = BitConverter.Int16BitsToHalf(0x0001);
            Half read = _bytes.PeekHalfBigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekHalfLittleEndianTest()
        {
            int offset = 0;
            Half expected = BitConverter.Int16BitsToHalf(0x0100);
            Half read = _bytes.PeekHalfLittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt32Test()
        {
            int offset = 0;
            int read = _bytes.PeekInt32(ref offset);
            Assert.Equal(0x03020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt32BigEndianTest()
        {
            int offset = 0;
            int read = _bytes.PeekInt32BigEndian(ref offset);
            Assert.Equal(0x00010203, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt32LittleEndianTest()
        {
            int offset = 0;
            int read = _bytes.PeekInt32LittleEndian(ref offset);
            Assert.Equal(0x03020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt32Test()
        {
            int offset = 0;
            uint read = _bytes.PeekUInt32(ref offset);
            Assert.Equal((uint)0x03020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt32BigEndianTest()
        {
            int offset = 0;
            uint read = _bytes.PeekUInt32BigEndian(ref offset);
            Assert.Equal((uint)0x00010203, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt32LittleEndianTest()
        {
            int offset = 0;
            uint read = _bytes.PeekUInt32LittleEndian(ref offset);
            Assert.Equal((uint)0x03020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDWORDTest()
        {
            int offset = 0;
            uint read = _bytes.PeekDWORD(ref offset);
            Assert.Equal((uint)0x03020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDWORDBigEndianTest()
        {
            int offset = 0;
            uint read = _bytes.PeekDWORDBigEndian(ref offset);
            Assert.Equal((uint)0x00010203, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDWORDLittleEndianTest()
        {
            int offset = 0;
            uint read = _bytes.PeekDWORDLittleEndian(ref offset);
            Assert.Equal((uint)0x03020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekSingleTest()
        {
            int offset = 0;
            float expected = BitConverter.Int32BitsToSingle(0x03020100);
            float read = _bytes.PeekSingle(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekSingleBigEndianTest()
        {
            int offset = 0;
            float expected = BitConverter.Int32BitsToSingle(0x00010203);
            float read = _bytes.PeekSingleBigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekSingleLittleEndianTest()
        {
            int offset = 0;
            float expected = BitConverter.Int32BitsToSingle(0x03020100);
            float read = _bytes.PeekSingleLittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt64Test()
        {
            int offset = 0;
            long read = _bytes.PeekInt64(ref offset);
            Assert.Equal(0x0706050403020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt64BigEndianTest()
        {
            int offset = 0;
            long read = _bytes.PeekInt64BigEndian(ref offset);
            Assert.Equal(0x0001020304050607, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt64LittleEndianTest()
        {
            int offset = 0;
            long read = _bytes.PeekInt64LittleEndian(ref offset);
            Assert.Equal(0x0706050403020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt64Test()
        {
            int offset = 0;
            ulong read = _bytes.PeekUInt64(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt64BigEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.PeekUInt64BigEndian(ref offset);
            Assert.Equal((ulong)0x0001020304050607, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt64LittleEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.PeekUInt64LittleEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekQWORDTest()
        {
            int offset = 0;
            ulong read = _bytes.PeekQWORD(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekQWORDBigEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.PeekQWORDBigEndian(ref offset);
            Assert.Equal((ulong)0x0001020304050607, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekQWORDLittleEndianTest()
        {
            int offset = 0;
            ulong read = _bytes.PeekQWORDLittleEndian(ref offset);
            Assert.Equal((ulong)0x0706050403020100, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDoubleTest()
        {
            int offset = 0;
            double expected = BitConverter.Int64BitsToDouble(0x0706050403020100);
            double read = _bytes.PeekDouble(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDoubleBigEndianTest()
        {
            int offset = 0;
            double expected = BitConverter.Int64BitsToDouble(0x0001020304050607);
            double read = _bytes.PeekDoubleBigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDoubleLittleEndianTest()
        {
            int offset = 0;
            double expected = BitConverter.Int64BitsToDouble(0x0706050403020100);
            double read = _bytes.PeekDoubleLittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekGuidTest()
        {
            int offset = 0;
            var expected = new Guid(_bytes);
            Guid read = _bytes.PeekGuid(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekGuidBigEndianTest()
        {
            int offset = 0;
            var expected = new Guid(_guidBigEndianbytes);
            Guid read = _bytes.PeekGuidBigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekGuidLittleEndianTest()
        {
            int offset = 0;
            var expected = new Guid(_bytes);
            Guid read = _bytes.PeekGuidLittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt128Test()
        {
            int offset = 0;
            var expected = (Int128)new BigInteger(_bytes);
            Int128 read = _bytes.PeekInt128(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt128BigEndianTest()
        {
            int offset = 0;
            var reversed = Enumerable.Reverse(_bytes).ToArray();
            var expected = (Int128)new BigInteger(reversed);
            Int128 read = _bytes.PeekInt128BigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekInt128LittleEndianTest()
        {
            int offset = 0;
            var expected = (Int128)new BigInteger(_bytes);
            Int128 read = _bytes.PeekInt128LittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt128Test()
        {
            int offset = 0;
            var expected = (UInt128)new BigInteger(_bytes);
            UInt128 read = _bytes.PeekUInt128(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt128BigEndianTest()
        {
            int offset = 0;
            var reversed = Enumerable.Reverse(_bytes).ToArray();
            var expected = (UInt128)new BigInteger(reversed);
            UInt128 read = _bytes.PeekUInt128BigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekUInt128LittleEndianTest()
        {
            int offset = 0;
            var expected = (UInt128)new BigInteger(_bytes);
            UInt128 read = _bytes.PeekUInt128LittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDecimalTest()
        {
            int offset = 0;
            decimal expected = 0.0123456789M;
            decimal read = _decimalBytes.PeekDecimal(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDecimalBigEndianTest()
        {
            int offset = 0;
            decimal expected = 0.0123456789M;
            decimal read = Enumerable.Reverse(_decimalBytes).ToArray().PeekDecimalBigEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        [Fact]
        public void PeekDecimalLittleEndianTest()
        {
            int offset = 0;
            decimal expected = 0.0123456789M;
            decimal read = _decimalBytes.PeekDecimalLittleEndian(ref offset);
            Assert.Equal(expected, read);
            Assert.Equal(0, offset);
        }

        #endregion

        #region Try Read Numeric

        [Fact]
        public void TryReadByteTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadByte(ref offset, out byte read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadByteValueTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadByteValue(ref offset, out byte read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadBytesTest()
        {
            int offset = 0, length = 4;
            bool actual = Array.Empty<byte>().TryReadBytes(ref offset, length, out byte[] read);
            Assert.False(actual);
            Assert.Empty(read);
        }

        [Fact]
        public void TryReadBytesZeroLengthAtEndTest()
        {
            int offset = _bytes.Length;
            bool actual = _bytes.TryReadBytes(ref offset, 0, out byte[] read);
            Assert.True(actual);
            Assert.Empty(read);
        }

        [Fact]
        public void TryReadSByteTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadSByte(ref offset, out sbyte read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadCharTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadChar(ref offset, out char read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt16Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt16(ref offset, out short read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt16BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt16BigEndian(ref offset, out short read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt16LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt16LittleEndian(ref offset, out short read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt16Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt16(ref offset, out ushort read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt16BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt16BigEndian(ref offset, out ushort read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt16LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt16LittleEndian(ref offset, out ushort read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadWORDTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadWORD(ref offset, out ushort read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadWORDBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadWORDBigEndian(ref offset, out ushort read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadWORDLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadWORDLittleEndian(ref offset, out ushort read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadHalfTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadHalf(ref offset, out Half read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadHalfBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadHalfBigEndian(ref offset, out Half read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadHalfLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadHalfLittleEndian(ref offset, out Half read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt32Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt32(ref offset, out int read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt32BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt32BigEndian(ref offset, out int read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt32LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt32LittleEndian(ref offset, out int read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt32Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt32(ref offset, out uint read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt32BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt32BigEndian(ref offset, out uint read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt32LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt32LittleEndian(ref offset, out uint read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDWORDTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDWORD(ref offset, out uint read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDWORDBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDWORDBigEndian(ref offset, out uint read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDWORDLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDWORDLittleEndian(ref offset, out uint read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadSingleTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadSingle(ref offset, out float read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadSingleBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadSingleBigEndian(ref offset, out float read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadSingleLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadSingleLittleEndian(ref offset, out float read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt64Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt64(ref offset, out long read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt64BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt64BigEndian(ref offset, out long read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt64LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt64LittleEndian(ref offset, out long read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt64Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt64(ref offset, out ulong read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt64BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt64BigEndian(ref offset, out ulong read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt64LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt64LittleEndian(ref offset, out ulong read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadQWORDTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadQWORD(ref offset, out ulong read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadQWORDBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadQWORDBigEndian(ref offset, out ulong read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadQWORDLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadQWORDLittleEndian(ref offset, out ulong read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDoubleTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDouble(ref offset, out double read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDoubleBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDoubleBigEndian(ref offset, out double read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDoubleLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDoubleLittleEndian(ref offset, out double read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadGuidTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadGuid(ref offset, out Guid read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadGuidBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadGuidBigEndian(ref offset, out Guid read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadGuidLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadGuidLittleEndian(ref offset, out Guid read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt128Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt128(ref offset, out Int128 read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt128BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt128BigEndian(ref offset, out Int128 read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadInt128LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadInt128LittleEndian(ref offset, out Int128 read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt128Test()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt128(ref offset, out UInt128 read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt128BigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt128BigEndian(ref offset, out UInt128 read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadUInt128LittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadUInt128LittleEndian(ref offset, out UInt128 read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDecimalTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDecimal(ref offset, out decimal read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDecimalBigEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDecimalBigEndian(ref offset, out decimal read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        [Fact]
        public void TryReadDecimalLittleEndianTest()
        {
            int offset = 0;
            bool actual = Array.Empty<byte>().TryReadDecimalLittleEndian(ref offset, out decimal read);
            Assert.False(actual);
            Assert.Equal(default, read);
        }

        #endregion

        #region ReadNullTerminatedString

        [Fact]
        public void ReadNullTerminatedAnsiStringTest()
        {
            int offset = 0;
            byte[] bytes = [0x41, 0x42, 0x43, 0x00];
            string? actual = bytes.ReadNullTerminatedString(ref offset, Encoding.ASCII);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadNullTerminatedLatin1StringTest()
        {
            int offset = 0;
            byte[] bytes = [0x41, 0x42, 0x43, 0x00];
            string? actual = bytes.ReadNullTerminatedString(ref offset, Encoding.Latin1);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadNullTerminatedUTF8StringTest()
        {
            int offset = 0;
            byte[] bytes = [0x41, 0x42, 0x43, 0x00];
            string? actual = bytes.ReadNullTerminatedString(ref offset, Encoding.UTF8);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadNullTerminatedUnicodeStringTest()
        {
            int offset = 0;
            byte[] bytes = [0x41, 0x00, 0x42, 0x00, 0x43, 0x00, 0x00, 0x00];
            string? actual = bytes.ReadNullTerminatedString(ref offset, Encoding.Unicode);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadNullTerminatedBigEndianUnicodeStringTest()
        {
            int offset = 0;
            byte[] bytes = [0x00, 0x41, 0x00, 0x42, 0x00, 0x43, 0x00, 0x00];
            string? actual = bytes.ReadNullTerminatedString(ref offset, Encoding.BigEndianUnicode);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadNullTerminatedUTF32StringTest()
        {
            int offset = 0;
            byte[] bytes = [0x41, 0x00, 0x00, 0x00, 0x42, 0x00, 0x00, 0x00, 0x43, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00];
            string? actual = bytes.ReadNullTerminatedString(ref offset, Encoding.UTF32);
            Assert.Equal("ABC", actual);
        }

        #endregion

        #region ReadPrefixedString

        [Fact]
        public void ReadPrefixedAnsiStringTest()
        {
            int offset = 0;
            byte[] bytes = [0x03, 0x41, 0x42, 0x43];
            string? actual = bytes.ReadPrefixedAnsiString(ref offset);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadPrefixedLatin1StringTest()
        {
            int offset = 0;
            byte[] bytes = [0x03, 0x41, 0x42, 0x43];
            string? actual = bytes.ReadPrefixedLatin1String(ref offset);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadPrefixedUnicodeStringTest()
        {
            int offset = 0;
            byte[] bytes = [0x03, 0x00, 0x41, 0x00, 0x42, 0x00, 0x43, 0x00];
            string? actual = bytes.ReadPrefixedUnicodeString(ref offset);
            Assert.Equal("ABC", actual);
        }

        [Fact]
        public void ReadPrefixedBigEndianUnicodeStringTest()
        {
            int offset = 0;
            byte[] bytes = [0x00, 0x03, 0x00, 0x41, 0x00, 0x42, 0x00, 0x43];
            string? actual = bytes.ReadPrefixedBigEndianUnicodeString(ref offset);
            Assert.Equal("ABC", actual);
        }

        #endregion

        #region ReadStringsFrom

        [Fact]
        public void ReadStringsFrom_Null_Null()
        {
            byte[]? arr = null;
            var actual = arr.ReadStringsFrom(3);
            Assert.Null(actual);
        }

        [Fact]
        public void ReadStringsFrom_Empty_Null()
        {
            byte[]? arr = [];
            var actual = arr.ReadStringsFrom(3);
            Assert.Null(actual);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(2048)]
        public void ReadStringsFrom_InvalidLimit_Empty(int charLimit)
        {
            byte[]? arr = new byte[1024];
            var actual = arr.ReadStringsFrom(charLimit);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsFrom_NoValidStrings_Empty()
        {
            byte[]? arr = new byte[1024];
            var actual = arr.ReadStringsFrom(4);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsFrom_AsciiStrings_Filled()
        {
            byte[]? arr =
            [
                .. Encoding.ASCII.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = arr.ReadStringsFrom(4);
            Assert.NotNull(actual);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsFrom_Latin1Strings_Filled()
        {
            byte[]? arr =
            [
                .. Encoding.Latin1.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = arr.ReadStringsFrom(4);
            Assert.NotNull(actual);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsFrom_UTF16_Filled()
        {
            byte[]? arr =
            [
                .. Encoding.Unicode.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = arr.ReadStringsFrom(4);
            Assert.NotNull(actual);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsFrom_Mixed_Filled()
        {
            byte[]? arr =
            [
                .. Encoding.ASCII.GetBytes("TEST1"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("TWO1"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("DATA1"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("TEST2"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("TWO2"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("DATA2"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("TEST3"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("TWO3"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("DATA3"),
                .. new byte[] { 0x00 },
            ];
            var actual = arr.ReadStringsFrom(5);
            Assert.NotNull(actual);
            Assert.Equal(6, actual.Count);
        }

        /// <summary>
        /// This test is here mainly for performance testing
        /// and should not be enabled unless there are changes
        /// to the core reading methods that need comparison.
        /// </summary>
        // [Fact]
        // public void ReadStringsFrom_Mixed_MASSIVE()
        // {
        //     byte[]? arr =
        //     [
        //         .. Encoding.ASCII.GetBytes("TEST1"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.ASCII.GetBytes("TWO1"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.ASCII.GetBytes("DATA1"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.UTF8.GetBytes("TEST2"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.UTF8.GetBytes("TWO2"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.UTF8.GetBytes("DATA2"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.Unicode.GetBytes("TEST3"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.Unicode.GetBytes("TWO3"),
        //         .. new byte[] { 0x00 },
        //         .. Encoding.Unicode.GetBytes("DATA3"),
        //         .. new byte[] { 0x00 },
        //     ];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     arr = [.. arr, .. arr, .. arr, .. arr];
        //     // arr = [.. arr, .. arr, .. arr, .. arr];
        //     // arr = [.. arr, .. arr, .. arr, .. arr];

        //     var actual = arr.ReadStringsFrom(5);
        //     Assert.NotNull(actual);
        //     Assert.NotEmpty(actual);
        // }

        #endregion

        #region ReadStringsWithEncoding

        [Fact]
        public void ReadStringsWithEncoding_Null_Empty()
        {
            byte[]? bytes = null;
            var actual = bytes.ReadStringsWithEncoding(1, Encoding.ASCII);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_Empty_Empty()
        {
            byte[]? bytes = [];
            var actual = bytes.ReadStringsWithEncoding(1, Encoding.ASCII);
            Assert.Empty(actual);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(2048)]
        public void ReadStringsWithEncoding_InvalidLimit_Empty(int charLimit)
        {
            byte[]? bytes = new byte[1024];
            var actual = bytes.ReadStringsWithEncoding(charLimit, Encoding.ASCII);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_NoValidStrings_Empty()
        {
            byte[]? bytes = new byte[1024];
            var actual = bytes.ReadStringsWithEncoding(5, Encoding.ASCII);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_AsciiStrings_Filled()
        {
            byte[]? bytes =
            [
                .. Encoding.ASCII.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("ONE"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.ASCII.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = bytes.ReadStringsWithEncoding(4, Encoding.ASCII);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsWithEncoding_InvalidAsciiChars_Empty()
        {
            byte[]? arr =
            [
                0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
                0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
                0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17,
                0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
                .. Enumerable.Range(0x80, 0x80).Select(i => (byte)i),
            ];
            var actual = arr.ReadStringsWithEncoding(1, Encoding.ASCII);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_Latin1_Filled()
        {
            byte[]? bytes =
            [
                .. Encoding.Latin1.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("ONE"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.Latin1.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = bytes.ReadStringsWithEncoding(4, Encoding.Latin1);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsWithEncoding_InvalidLatin1Chars_Empty()
        {
            byte[]? arr =
            [
                0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
                0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
                0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17,
                0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
                0x80, 0x81, 0x82, 0x83, 0x84, 0x85, 0x86, 0x87,
                0x88, 0x89, 0x8A, 0x8B, 0x8C, 0x8D, 0x8E, 0x8F,
                0x90, 0x91, 0x92, 0x93, 0x94, 0x95, 0x96, 0x97,
                0x98, 0x99, 0x9A, 0x9B, 0x9C, 0x9D, 0x9E, 0x9F,
            ];
            var actual = arr.ReadStringsWithEncoding(1, Encoding.Latin1);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_UTF8_Filled()
        {
            byte[]? bytes =
            [
                .. Encoding.UTF8.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.UTF8.GetBytes("ONE"),
                .. new byte[] { 0x00 },
                .. Encoding.UTF8.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.UTF8.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = bytes.ReadStringsWithEncoding(4, Encoding.UTF8);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsWithEncoding_InvalidUTF8Chars_Empty()
        {
            byte[]? arr =
            [
                0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
                0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
                0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17,
                0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
                .. Enumerable.Range(0x80, 0x42).Select(i => (byte)i),
                0xF5, 0xF6, 0xF7, 0xF8, 0xF9, 0xFA, 0xFB, 0xFC,
                0xFD, 0xFE, 0xFF,
            ];
            var actual = arr.ReadStringsWithEncoding(1, Encoding.UTF8);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_UTF16_Filled()
        {
            byte[]? bytes =
            [
                .. Encoding.Unicode.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("ONE"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.Unicode.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = bytes.ReadStringsWithEncoding(4, Encoding.Unicode);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsWithEncoding_InvalidUTF16Chars_Empty()
        {
            byte[]? arr =
            [
                0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
                0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
                0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17,
                0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
            ];
            var actual = arr.ReadStringsWithEncoding(1, Encoding.Unicode);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        [Fact]
        public void ReadStringsWithEncoding_UTF32_Filled()
        {
            byte[]? bytes =
            [
                .. Encoding.UTF32.GetBytes("TEST"),
                .. new byte[] { 0x00 },
                .. Encoding.UTF32.GetBytes("ONE"),
                .. new byte[] { 0x00 },
                .. Encoding.UTF32.GetBytes("TWO"),
                .. new byte[] { 0x00 },
                .. Encoding.UTF32.GetBytes("DATA"),
                .. new byte[] { 0x00 },
            ];
            var actual = bytes.ReadStringsWithEncoding(4, Encoding.UTF32);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void ReadStringsWithEncoding_InvalidUTF32Chars_Empty()
        {
            byte[]? arr =
            [
                0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07,
                0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
                0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17,
                0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
            ];
            var actual = arr.ReadStringsWithEncoding(1, Encoding.UTF32);
            Assert.NotNull(actual);
            Assert.Empty(actual);
        }

        #endregion
    }
}
