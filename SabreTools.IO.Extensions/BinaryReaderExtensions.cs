using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SabreTools.IO.Extensions
{
    /// <summary>
    /// Extensions for BinaryReader
    /// </summary>
    public static class BinaryReaderExtensions
    {
        #region Read Numeric

        /// <inheritdoc cref="BinaryReader.ReadInt16"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static short ReadInt16BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(2);
            return buffer.ToInt16BigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadInt16"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static short ReadInt16LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(2);
            return buffer.ToInt16LittleEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt16"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort ReadUInt16BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(2);
            return buffer.ToUInt16BigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt16"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort ReadUInt16LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(2);
            return buffer.ToUInt16LittleEndian();
        }

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        public static ushort ReadWORD(this BinaryReader reader)
            => reader.ReadUInt16();

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort ReadWORDBigEndian(this BinaryReader reader)
            => reader.ReadUInt16BigEndian();

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort ReadWORDLittleEndian(this BinaryReader reader)
            => reader.ReadUInt16LittleEndian();

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a Half from the underlying stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Half ReadHalf(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadHalfLittleEndian();
            else
                return reader.ReadHalfBigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadHalf"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static Half ReadHalfBigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(2);
            return buffer.ToHalfBigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadHalf"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static Half ReadHalfLittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(2);
            return buffer.ToHalfLittleEndian();
        }
#endif

        /// <inheritdoc cref="BinaryReader.ReadInt32"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static int ReadInt32BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(4);
            return buffer.ToInt32BigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadInt32"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static int ReadInt32LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(4);
            return buffer.ToInt32LittleEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt32"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint ReadUInt32BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(4);
            return buffer.ToUInt32BigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt32"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint ReadUInt32LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(4);
            return buffer.ToUInt32LittleEndian();
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        public static uint ReadDWORD(this BinaryReader reader)
            => reader.ReadUInt32();

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint ReadDWORDBigEndian(this BinaryReader reader)
            => reader.ReadUInt32BigEndian();

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint ReadDWORDLittleEndian(this BinaryReader reader)
            => reader.ReadUInt32LittleEndian();

        /// <inheritdoc cref="BinaryReader.ReadSingle"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static float ReadSingleBigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(4);
            return buffer.ToSingleBigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadSingle"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static float ReadSingleLittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(4);
            return buffer.ToSingleLittleEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadInt64"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static long ReadInt64BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(8);
            return buffer.ToInt64BigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadInt64"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static long ReadInt64LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(8);
            return buffer.ToInt64LittleEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt64"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong ReadUInt64BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(8);
            return buffer.ToUInt64BigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt64"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong ReadUInt64LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(8);
            return buffer.ToUInt64LittleEndian();
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong ReadQWORD(this BinaryReader reader)
            => reader.ReadUInt64();

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong ReadQWORDBigEndian(this BinaryReader reader)
            => reader.ReadUInt64BigEndian();

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong ReadQWORDLittleEndian(this BinaryReader reader)
            => reader.ReadUInt64LittleEndian();

        /// <inheritdoc cref="BinaryReader.ReadDouble"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static double ReadDoubleBigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(8);
            return buffer.ToDoubleBigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadDouble"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static double ReadDoubleLittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(8);
            return buffer.ToDoubleLittleEndian();
        }

        /// <summary>
        /// Read a Guid from the underlying stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Guid ReadGuid(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadGuidLittleEndian();
            else
                return reader.ReadGuidBigEndian();
        }

        /// <summary>
        /// Read a Guid from the underlying stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Guid ReadGuidBigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToGuidBigEndian();
        }

        /// <summary>
        /// Read a Guid from the underlying stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Guid ReadGuidLittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToGuidLittleEndian();
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Read an Int128 from the underlying stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int128 ReadInt128(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadInt128LittleEndian();
            else
                return reader.ReadInt128BigEndian();
        }

        /// <summary>
        /// Read an Int128 from the underlying stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int128 ReadInt128BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToInt128BigEndian();
        }

        /// <summary>
        /// Read an Int128 from the underlying stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int128 ReadInt128LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToInt128LittleEndian();
        }

        /// <summary>
        /// Read a UInt128 from the underlying stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt128 ReadUInt128(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadUInt128LittleEndian();
            else
                return reader.ReadUInt128BigEndian();
        }

        /// <summary>
        /// Read a UInt128 from the underlying stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt128 ReadUInt128BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToUInt128BigEndian();
        }

        /// <summary>
        /// Read a UInt128 from the underlying stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt128 ReadUInt128LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToUInt128LittleEndian();
        }
#endif

        /// <inheritdoc cref="BinaryReader.ReadDecimal"/>
        /// <remarks>Reads in big-endian format</remarks>
        public static decimal ReadDecimalBigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToDecimalBigEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadDecimal"/>
        /// <remarks>Reads in little-endian format</remarks>
        public static decimal ReadDecimalLittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(16);
            return buffer.ToDecimalLittleEndian();
        }

        #endregion

        #region Peek Numeric

        /// <summary>
        /// Peek a UInt8 from the base stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static byte PeekByte(this BinaryReader reader)
        {
            byte value = reader.ReadByte();
            reader.BaseStream.Seek(-1, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt8 from the base stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static byte PeekByteValue(this BinaryReader reader)
            => reader.PeekByte();

        /// <summary>
        /// Peek a UInt8[] from the base stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static byte[] PeekBytes(this BinaryReader reader, int count)
        {
            byte[] value = reader.ReadBytes(count);
            reader.BaseStream.Seek(-count, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int8 from the base stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static sbyte PeekSByte(this BinaryReader reader)
        {
            sbyte value = reader.ReadSByte();
            reader.BaseStream.Seek(-1, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static short PeekInt16(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekInt16LittleEndian();
            else
                return reader.PeekInt16BigEndian();
        }

        /// <summary>
        /// Peek an Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static short PeekInt16BigEndian(this BinaryReader reader)
        {
            short value = reader.ReadInt16BigEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static short PeekInt16LittleEndian(this BinaryReader reader)
        {
            short value = reader.ReadInt16LittleEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekUInt16(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekUInt16LittleEndian();
            else
                return reader.PeekUInt16BigEndian();
        }

        /// <summary>
        /// Peek a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekUInt16BigEndian(this BinaryReader reader)
        {
            ushort value = reader.ReadUInt16BigEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekUInt16LittleEndian(this BinaryReader reader)
        {
            ushort value = reader.ReadUInt16LittleEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekWORD(this BinaryReader reader)
            => reader.PeekUInt16();

        /// <summary>
        /// Peek a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekWORDBigEndian(this BinaryReader reader)
            => reader.PeekUInt16BigEndian();

        /// <summary>
        /// Peek a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekWORDLittleEndian(this BinaryReader reader)
            => reader.PeekUInt16LittleEndian();

#if NET5_0_OR_GREATER
        /// <summary>
        /// Peek a Half from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Half PeekHalf(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekHalfLittleEndian();
            else
                return reader.PeekHalfBigEndian();
        }

        /// <summary>
        /// Peek a Half from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Half PeekHalfBigEndian(this BinaryReader reader)
        {
            Half value = reader.ReadHalfBigEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Half from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Half PeekHalfLittleEndian(this BinaryReader reader)
        {
            Half value = reader.ReadHalfLittleEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }
#endif

        /// <summary>
        /// Peek an Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static int PeekInt32(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekInt32LittleEndian();
            else
                return reader.PeekInt32BigEndian();
        }

        /// <summary>
        /// Peek an Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static int PeekInt32BigEndian(this BinaryReader reader)
        {
            int value = reader.ReadInt32BigEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static int PeekInt32LittleEndian(this BinaryReader reader)
        {
            int value = reader.ReadInt32LittleEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekUInt32(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekUInt32LittleEndian();
            else
                return reader.PeekUInt32BigEndian();
        }

        /// <summary>
        /// Peek a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekUInt32BigEndian(this BinaryReader reader)
        {
            uint value = reader.ReadUInt32BigEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekUInt32LittleEndian(this BinaryReader reader)
        {
            uint value = reader.ReadUInt32LittleEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekDWORD(this BinaryReader reader)
            => reader.PeekUInt32();

        /// <summary>
        /// Peek a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekDWORDBigEndian(this BinaryReader reader)
            => reader.PeekUInt32BigEndian();

        /// <summary>
        /// Peek a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekDWORDLittleEndian(this BinaryReader reader)
            => reader.PeekUInt32LittleEndian();

        /// <summary>
        /// Peek a Single from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static float PeekSingle(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekSingleLittleEndian();
            else
                return reader.PeekSingleBigEndian();
        }

        /// <summary>
        /// Peek a Single from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static float PeekSingleBigEndian(this BinaryReader reader)
        {
            float value = reader.ReadSingleBigEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Single from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static float PeekSingleLittleEndian(this BinaryReader reader)
        {
            float value = reader.ReadSingleLittleEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static long PeekInt64(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekInt64LittleEndian();
            else
                return reader.PeekInt64BigEndian();
        }

        /// <summary>
        /// Peek an Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static long PeekInt64BigEndian(this BinaryReader reader)
        {
            long value = reader.ReadInt64BigEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static long PeekInt64LittleEndian(this BinaryReader reader)
        {
            long value = reader.ReadInt64LittleEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekUInt64(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekUInt64LittleEndian();
            else
                return reader.PeekUInt64BigEndian();
        }

        /// <summary>
        /// Peek a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekUInt64BigEndian(this BinaryReader reader)
        {
            ulong value = reader.ReadUInt64BigEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekUInt64LittleEndian(this BinaryReader reader)
        {
            ulong value = reader.ReadUInt64LittleEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekQWORD(this BinaryReader reader)
            => reader.PeekUInt64();

        /// <summary>
        /// Peek a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekQWORDBigEndian(this BinaryReader reader)
            => reader.PeekUInt64BigEndian();

        /// <summary>
        /// Peek a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekQWORDLittleEndian(this BinaryReader reader)
            => reader.PeekUInt64LittleEndian();

        /// <summary>
        /// Peek a Double from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static double PeekDouble(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekDoubleLittleEndian();
            else
                return reader.PeekDoubleBigEndian();
        }

        /// <summary>
        /// Peek a Double from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static double PeekDoubleBigEndian(this BinaryReader reader)
        {
            double value = reader.ReadDoubleBigEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Double from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static double PeekDoubleLittleEndian(this BinaryReader reader)
        {
            double value = reader.ReadDoubleLittleEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Guid from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Guid PeekGuid(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekGuidLittleEndian();
            else
                return reader.PeekGuidBigEndian();
        }

        /// <summary>
        /// Peek a Guid from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Guid PeekGuidBigEndian(this BinaryReader reader)
        {
            Guid value = reader.ReadGuidBigEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Guid from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Guid PeekGuidLittleEndian(this BinaryReader reader)
        {
            Guid value = reader.ReadGuidLittleEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Peek an Int128 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int128 PeekInt128(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekInt128LittleEndian();
            else
                return reader.PeekInt128BigEndian();
        }

        /// <summary>
        /// Peek an Int128 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int128 PeekInt128BigEndian(this BinaryReader reader)
        {
            Int128 value = reader.ReadInt128BigEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int128 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int128 PeekInt128LittleEndian(this BinaryReader reader)
        {
            Int128 value = reader.ReadInt128LittleEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt128 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt128 PeekUInt128(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekUInt128LittleEndian();
            else
                return reader.PeekUInt128BigEndian();
        }

        /// <summary>
        /// Peek a UInt128 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt128 PeekUInt128BigEndian(this BinaryReader reader)
        {
            UInt128 value = reader.ReadUInt128BigEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt128 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt128 PeekUInt128LittleEndian(this BinaryReader reader)
        {
            UInt128 value = reader.ReadUInt128LittleEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }
#endif

        /// <summary>
        /// Peek a Decimal from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static decimal PeekDecimal(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekDecimalLittleEndian();
            else
                return reader.PeekDecimalBigEndian();
        }

        /// <summary>
        /// Peek a Decimal from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static decimal PeekDecimalBigEndian(this BinaryReader reader)
        {
            decimal value = reader.ReadDecimalBigEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Decimal from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static decimal PeekDecimalLittleEndian(this BinaryReader reader)
        {
            decimal value = reader.ReadDecimalLittleEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        #endregion

        #region Try Read Numeric

        /// <summary>
        /// Read a UInt8 from the base stream
        /// </summary>
        public static bool TryReadByteValue(this BinaryReader reader, out byte value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 1)
            {
                value = default;
                return false;
            }

            value = reader.ReadByte();
            return true;
        }

        /// <summary>
        /// Read a UInt8[] from the base stream
        /// </summary>
        public static bool TryReadBytes(this BinaryReader reader, int count, out byte[] value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - count)
            {
                value = [];
                return false;
            }

            value = reader.ReadBytes(count);
            return true;
        }

        /// <summary>
        /// Read an Int8 from the base stream
        /// </summary>
        public static bool TryReadSByte(this BinaryReader reader, out sbyte value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 1)
            {
                value = default;
                return false;
            }

            value = reader.ReadSByte();
            return true;
        }

        /// <summary>
        /// Read a Char from the base stream
        /// </summary>
        public static bool TryReadChar(this BinaryReader reader, out char value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 1)
            {
                value = default;
                return false;
            }

            value = reader.ReadChar();
            return true;
        }

        /// <summary>
        /// Read an Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt16(this BinaryReader reader, out short value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadInt16LittleEndian(out value);
            else
                return reader.TryReadInt16BigEndian(out value);
        }

        /// <summary>
        /// Read an Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt16BigEndian(this BinaryReader reader, out short value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt16BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt16LittleEndian(this BinaryReader reader, out short value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt16LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt16(this BinaryReader reader, out ushort value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadUInt16LittleEndian(out value);
            else
                return reader.TryReadUInt16BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt16BigEndian(this BinaryReader reader, out ushort value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt16BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt16LittleEndian(this BinaryReader reader, out ushort value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt16LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadWORD(this BinaryReader reader, out ushort value)
            => reader.TryReadUInt16(out value);

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadWORDBigEndian(this BinaryReader reader, out ushort value)
            => reader.TryReadUInt16BigEndian(out value);

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadWORDLittleEndian(this BinaryReader reader, out ushort value)
            => reader.TryReadUInt16LittleEndian(out value);

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a Half from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadHalf(this BinaryReader reader, out Half value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadHalfLittleEndian(out value);
            else
                return reader.TryReadHalfBigEndian(out value);
        }

        /// <summary>
        /// Read a Half from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadHalfBigEndian(this BinaryReader reader, out Half value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default;
                return false;
            }

            value = reader.ReadHalfBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Half from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadHalfLittleEndian(this BinaryReader reader, out Half value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default;
                return false;
            }

            value = reader.ReadHalfLittleEndian();
            return true;
        }
#endif

        /// <summary>
        /// Read an Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt32(this BinaryReader reader, out int value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadInt32LittleEndian(out value);
            else
                return reader.TryReadInt32BigEndian(out value);
        }

        /// <summary>
        /// Read an Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt32BigEndian(this BinaryReader reader, out int value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt32BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt32LittleEndian(this BinaryReader reader, out int value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt32LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt32(this BinaryReader reader, out uint value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadUInt32LittleEndian(out value);
            else
                return reader.TryReadUInt32BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt32BigEndian(this BinaryReader reader, out uint value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt32BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt32LittleEndian(this BinaryReader reader, out uint value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt32LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDWORD(this BinaryReader reader, out uint value)
            => reader.TryReadUInt32(out value);

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDWORDBigEndian(this BinaryReader reader, out uint value)
            => reader.TryReadUInt32BigEndian(out value);

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDWORDLittleEndian(this BinaryReader reader, out uint value)
            => reader.TryReadUInt32LittleEndian(out value);

        /// <summary>
        /// Read a Single from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadSingle(this BinaryReader reader, out float value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadSingleLittleEndian(out value);
            else
                return reader.TryReadSingleBigEndian(out value);
        }

        /// <summary>
        /// Read a Single from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadSingleBigEndian(this BinaryReader reader, out float value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default;
                return false;
            }

            value = reader.ReadSingleBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Single from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadSingleLittleEndian(this BinaryReader reader, out float value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default;
                return false;
            }

            value = reader.ReadSingleLittleEndian();
            return true;
        }

        /// <summary>
        /// Read an Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt64(this BinaryReader reader, out long value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadInt64LittleEndian(out value);
            else
                return reader.TryReadInt64BigEndian(out value);
        }

        /// <summary>
        /// Read an Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt64BigEndian(this BinaryReader reader, out long value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt64BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt64LittleEndian(this BinaryReader reader, out long value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt64BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt64(this BinaryReader reader, out ulong value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadUInt64LittleEndian(out value);
            else
                return reader.TryReadUInt64BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt64BigEndian(this BinaryReader reader, out ulong value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt64BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt64LittleEndian(this BinaryReader reader, out ulong value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt64LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadQWORD(this BinaryReader reader, out ulong value)
            => reader.TryReadUInt64(out value);

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadQWORDBigEndian(this BinaryReader reader, out ulong value)
            => reader.TryReadUInt64BigEndian(out value);

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadQWORDLittleEndian(this BinaryReader reader, out ulong value)
            => reader.TryReadUInt64LittleEndian(out value);

        /// <summary>
        /// Read a Double from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDouble(this BinaryReader reader, out double value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadDoubleLittleEndian(out value);
            else
                return reader.TryReadDoubleBigEndian(out value);
        }

        /// <summary>
        /// Read a Double from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDoubleBigEndian(this BinaryReader reader, out double value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default;
                return false;
            }

            value = reader.ReadDoubleBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Double from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDoubleLittleEndian(this BinaryReader reader, out double value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default;
                return false;
            }

            value = reader.ReadDoubleLittleEndian();
            return true;
        }

        /// <summary>
        /// Read a Guid from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadGuid(this BinaryReader reader, out Guid value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadGuidLittleEndian(out value);
            else
                return reader.TryReadGuidBigEndian(out value);
        }

        /// <summary>
        /// Read a Guid from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadGuidBigEndian(this BinaryReader reader, out Guid value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadGuidBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Guid from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadGuidLittleEndian(this BinaryReader reader, out Guid value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadGuidLittleEndian();
            return true;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Read an Int128 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt128(this BinaryReader reader, out Int128 value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadInt128LittleEndian(out value);
            else
                return reader.TryReadInt128BigEndian(out value);
        }

        /// <summary>
        /// Read an Int128 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt128BigEndian(this BinaryReader reader, out Int128 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt128BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int128 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt128LittleEndian(this BinaryReader reader, out Int128 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadInt128LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt128 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt128(this BinaryReader reader, out UInt128 value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadUInt128LittleEndian(out value);
            else
                return reader.TryReadUInt128BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt128 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt128BigEndian(this BinaryReader reader, out UInt128 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt128BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt128 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt128LittleEndian(this BinaryReader reader, out UInt128 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadUInt128LittleEndian();
            return true;
        }
#endif

        /// <summary>
        /// Read a Decimal from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDecimal(this BinaryReader reader, out decimal value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadDecimalLittleEndian(out value);
            else
                return reader.TryReadDecimalBigEndian(out value);
        }

        /// <summary>
        /// Read a Decimal from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDecimalBigEndian(this BinaryReader reader, out decimal value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadDecimalBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Decimal from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDecimalLittleEndian(this BinaryReader reader, out decimal value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default;
                return false;
            }

            value = reader.ReadDecimalLittleEndian();
            return true;
        }

        #endregion

        #region Read Null Terminated String

        /// <summary>
        /// Read a null-terminated string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedString(this BinaryReader reader, Encoding encoding)
        {
            // Short-circuit to explicit implementations
            if (encoding.CodePage == Encoding.ASCII.CodePage)
                return reader.ReadNullTerminatedAnsiString();
#if NET5_0_OR_GREATER
            else if (encoding.CodePage == Encoding.Latin1.CodePage)
                return reader.ReadNullTerminatedLatin1String();
#endif
            else if (encoding.CodePage == Encoding.UTF8.CodePage)
                return reader.ReadNullTerminatedUTF8String();
            else if (encoding.CodePage == Encoding.Unicode.CodePage)
                return reader.ReadNullTerminatedUnicodeString();
            else if (encoding.CodePage == Encoding.BigEndianUnicode.CodePage)
                return reader.ReadNullTerminatedBigEndianUnicodeString();
            else if (encoding.CodePage == Encoding.UTF32.CodePage)
                return reader.ReadNullTerminatedUTF32String();

            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            List<byte> buffer = [];
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                byte ch = reader.ReadByte();
                if (ch == '\0')
                    break;

                buffer.Add(ch);
            }

            return encoding.GetString([.. buffer]);
        }

        /// <summary>
        /// Read a null-terminated ASCII string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedAnsiString(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(reader);
            return Encoding.ASCII.GetString(buffer);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a null-terminated Latin1 string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedLatin1String(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(reader);
            return Encoding.Latin1.GetString(buffer);
        }
#endif

        /// <summary>
        /// Read a null-terminated UTF-8 string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedUTF8String(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(reader);
            return Encoding.ASCII.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-16 (Unicode) string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedUnicodeString(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte[] buffer = ReadUntilNull2Byte(reader);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-16 (Unicode) string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedBigEndianUnicodeString(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte[] buffer = ReadUntilNull2Byte(reader);
            return Encoding.BigEndianUnicode.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-32 string from the underlying stream
        /// </summary>
        public static string? ReadNullTerminatedUTF32String(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte[] buffer = ReadUntilNull4Byte(reader);
            return Encoding.UTF32.GetString(buffer);
        }

        #endregion

        #region Read Prefixed String

        /// <summary>
        /// Read a byte-prefixed ASCII string from the underlying stream
        /// </summary>
        public static string? ReadPrefixedAnsiString(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte size = reader.ReadByte();
            if (reader.BaseStream.Position + size > reader.BaseStream.Length)
                return null;

            byte[] buffer = reader.ReadBytes(size);
            return Encoding.ASCII.GetString(buffer);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a byte-prefixed Latin1 string from the underlying stream
        /// </summary>
        public static string? ReadPrefixedLatin1String(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            byte size = reader.ReadByte();
            if (reader.BaseStream.Position + size > reader.BaseStream.Length)
                return null;

            byte[] buffer = reader.ReadBytes(size);
            return Encoding.Latin1.GetString(buffer);
        }
#endif

        /// <summary>
        /// Read a ushort-prefixed Unicode string from the underlying stream
        /// </summary>
        public static string? ReadPrefixedUnicodeString(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            ushort size = reader.ReadUInt16LittleEndian();
            if (reader.BaseStream.Position + (size * 2) > reader.BaseStream.Length)
                return null;

            byte[] buffer = reader.ReadBytes(size * 2);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Read a ushort-prefixed Unicode string from the underlying stream
        /// </summary>
        public static string? ReadPrefixedBigEndianUnicodeString(this BinaryReader reader)
        {
            if (reader.BaseStream.Position >= reader.BaseStream.Length)
                return null;

            ushort size = reader.ReadUInt16BigEndian();
            if (reader.BaseStream.Position + (size * 2) > reader.BaseStream.Length)
                return null;

            byte[] buffer = reader.ReadBytes(size * 2);
            return Encoding.BigEndianUnicode.GetString(buffer);
        }

        #endregion

        #region Read Helpers

        /// <summary>
        /// Read bytes until a 1-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull1Byte(BinaryReader reader)
        {
            var bytes = new List<byte>();
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                byte next = reader.ReadByte();
                if (next == 0x00)
                    break;

                bytes.Add(next);
            }

            return [.. bytes];
        }

        /// <summary>
        /// Read bytes until a 2-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull2Byte(BinaryReader reader)
        {
            var bytes = new List<byte>();
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                ushort next = reader.ReadUInt16();
                if (next == 0x0000)
                    break;

                bytes.AddRange(BitConverter.GetBytes(next));
            }

            return [.. bytes];
        }

        /// <summary>
        /// Read bytes until a 4-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull4Byte(BinaryReader reader)
        {
            var bytes = new List<byte>();
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                uint next = reader.ReadUInt32();
                if (next == 0x00000000)
                    break;

                bytes.AddRange(BitConverter.GetBytes(next));
            }

            return [.. bytes];
        }

        #endregion
    }
}
