using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SabreTools.IO.Extensions
{
    /// <summary>
    /// Extensions for Streams
    /// </summary>
    public static class StreamReaderExtensions
    {
        #region Read Numeric

        /// <summary>
        /// Read a UInt8 from the stream
        /// </summary>
        public static byte ReadByteValue(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 1);
            return buffer[0];
        }

        /// <summary>
        /// Read a UInt8[] from the stream
        /// </summary>
        public static byte[] ReadBytes(this Stream stream, int count)
            => ReadExactlyToBuffer(stream, count);

        /// <summary>
        /// Read an Int8 from the stream
        /// </summary>
        public static sbyte ReadSByte(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 1);
            return (sbyte)buffer[0];
        }

        /// <summary>
        /// Read a Char from the stream
        /// </summary>
        public static char ReadChar(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 1);
            return (char)buffer[0];
        }

        /// <summary>
        /// Read an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static short ReadInt16(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadInt16LittleEndian();
            else
                return stream.ReadInt16BigEndian();
        }

        /// <summary>
        /// Read an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static short ReadInt16BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 2);
            return buffer.ToInt16BigEndian();
        }

        /// <summary>
        /// Read an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static short ReadInt16LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 2);
            return buffer.ToInt16LittleEndian();
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ushort ReadUInt16(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadUInt16LittleEndian();
            else
                return stream.ReadUInt16BigEndian();
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort ReadUInt16BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 2);
            return buffer.ToUInt16BigEndian();
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort ReadUInt16LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 2);
            return buffer.ToUInt16LittleEndian();
        }

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ushort ReadWORD(this Stream stream)
            => stream.ReadUInt16();

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort ReadWORDBigEndian(this Stream stream)
            => stream.ReadUInt16BigEndian();

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort ReadWORDLittleEndian(this Stream stream)
            => stream.ReadUInt16LittleEndian();

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a Half from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Half ReadHalf(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadHalfLittleEndian();
            else
                return stream.ReadHalfBigEndian();
        }

        /// <summary>
        /// Read a Half from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Half ReadHalfBigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 2);
            return buffer.ToHalfBigEndian();
        }

        /// <summary>
        /// Read a Half from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Half ReadHalfLittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 2);
            return buffer.ToHalfLittleEndian();
        }
#endif

        /// <summary>
        /// Read an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static int ReadInt32(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadInt32LittleEndian();
            else
                return stream.ReadInt32BigEndian();
        }

        /// <summary>
        /// Read an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static int ReadInt32BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 4);
            return buffer.ToInt32BigEndian();
        }

        /// <summary>
        /// Read an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static int ReadInt32LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 4);
            return buffer.ToInt32LittleEndian();
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static uint ReadUInt32(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadUInt32LittleEndian();
            else
                return stream.ReadUInt32BigEndian();
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint ReadUInt32BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 4);
            return buffer.ToUInt32BigEndian();
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint ReadUInt32LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 4);
            return buffer.ToUInt32LittleEndian();
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static uint ReadDWORD(this Stream stream)
            => stream.ReadUInt32();

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint ReadDWORDBigEndian(this Stream stream)
            => stream.ReadUInt32BigEndian();

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint ReadDWORDLittleEndian(this Stream stream)
            => stream.ReadUInt32LittleEndian();

        /// <summary>
        /// Read a Single from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static float ReadSingle(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadSingleLittleEndian();
            else
                return stream.ReadSingleBigEndian();
        }

        /// <summary>
        /// Read a Single from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static float ReadSingleBigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 4);
            return buffer.ToSingleBigEndian();
        }

        /// <summary>
        /// Read a Single from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static float ReadSingleLittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 4);
            return buffer.ToSingleLittleEndian();
        }

        /// <summary>
        /// Read an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static long ReadInt64(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadInt64LittleEndian();
            else
                return stream.ReadInt64BigEndian();
        }

        /// <summary>
        /// Read an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static long ReadInt64BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 8);
            return buffer.ToInt64BigEndian();
        }

        /// <summary>
        /// Read an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static long ReadInt64LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 8);
            return buffer.ToInt64LittleEndian();
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong ReadUInt64(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadUInt64LittleEndian();
            else
                return stream.ReadUInt64BigEndian();
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong ReadUInt64BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 8);
            return buffer.ToUInt64BigEndian();
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong ReadUInt64LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 8);
            return buffer.ToUInt64LittleEndian();
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong ReadQWORD(this Stream stream)
            => stream.ReadUInt64();

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong ReadQWORDBigEndian(this Stream stream)
            => stream.ReadUInt64BigEndian();

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong ReadQWORDLittleEndian(this Stream stream)
            => stream.ReadUInt64LittleEndian();

        /// <summary>
        /// Read a Double from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static double ReadDouble(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadDoubleLittleEndian();
            else
                return stream.ReadDoubleBigEndian();
        }

        /// <summary>
        /// Read a Double from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static double ReadDoubleBigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 8);
            return buffer.ToDoubleBigEndian();
        }

        /// <summary>
        /// Read a Double from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static double ReadDoubleLittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 8);
            return buffer.ToDoubleLittleEndian();
        }

        /// <summary>
        /// Read a Guid from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Guid ReadGuid(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadGuidLittleEndian();
            else
                return stream.ReadGuidBigEndian();
        }

        /// <summary>
        /// Read a Guid from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Guid ReadGuidBigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToGuidBigEndian();
        }

        /// <summary>
        /// Read a Guid from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Guid ReadGuidLittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToGuidLittleEndian();
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Read an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int128 ReadInt128(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadInt128LittleEndian();
            else
                return stream.ReadInt128BigEndian();
        }

        /// <summary>
        /// Read an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int128 ReadInt128BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToInt128BigEndian();
        }

        /// <summary>
        /// Read an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int128 ReadInt128LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToInt128LittleEndian();
        }

        /// <summary>
        /// Read a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt128 ReadUInt128(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadUInt128LittleEndian();
            else
                return stream.ReadUInt128BigEndian();
        }

        /// <summary>
        /// Read a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt128 ReadUInt128BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToUInt128BigEndian();
        }

        /// <summary>
        /// Read a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt128 ReadUInt128LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToUInt128LittleEndian();
        }
#endif

        /// <summary>
        /// Read a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static decimal ReadDecimal(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadDecimalLittleEndian();
            else
                return stream.ReadDecimalBigEndian();
        }

        /// <summary>
        /// Read a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static decimal ReadDecimalBigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToDecimalBigEndian();
        }

        /// <summary>
        /// Read a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static decimal ReadDecimalLittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 16);
            return buffer.ToDecimalLittleEndian();
        }

        /// <summary>
        /// Read a number of bytes from the stream to a buffer
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown if <paramref name="length"/> is an invalid value.
        /// </exception>
        /// <exception cref="EndOfStreamException">
        /// Thrown if the requested <paramref name="length"/> is greater
        /// than the read bytes from <paramref name="content"/>.
        /// length.
        /// </exception>
        private static byte[] ReadExactlyToBuffer(Stream stream, int length)
        {
            // If we have an invalid length
            if (length < 0)
                throw new ArgumentOutOfRangeException($"{nameof(length)} must be 0 or a positive value, {length} requested");

            // Handle the 0-byte case
            if (length == 0)
                return [];

            // Handle the general case, forcing a read of the correct length
            byte[] buffer = new byte[length];
            int read = stream.Read(buffer, 0, length);
            if (read < length)
                throw new EndOfStreamException($"Requested to read {length} bytes from {nameof(stream)}, {read} returned");

            return buffer;
        }

        #endregion

        #region Peek Numeric

        /// <summary>
        /// Peek a UInt8 from the stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static byte PeekByte(this Stream stream)
        {
            byte value = stream.ReadByteValue();
            stream.Seek(-1, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt8 from the stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static byte PeekByteValue(this Stream stream)
            => stream.PeekByte();

        /// <summary>
        /// Peek a UInt8[] from the stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static byte[] PeekBytes(this Stream stream, int count)
        {
            byte[] value = stream.ReadBytes(count);
            stream.Seek(-count, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int8 from the stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static sbyte PeekSByte(this Stream stream)
        {
            sbyte value = stream.ReadSByte();
            stream.Seek(-1, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Char from the stream
        /// </summary>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static char PeekChar(this Stream stream)
        {
            char value = stream.ReadChar();
            stream.Seek(-1, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static short PeekInt16(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekInt16LittleEndian();
            else
                return stream.PeekInt16BigEndian();
        }

        /// <summary>
        /// Peek an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static short PeekInt16BigEndian(this Stream stream)
        {
            short value = stream.ReadInt16BigEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static short PeekInt16LittleEndian(this Stream stream)
        {
            short value = stream.ReadInt16LittleEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekUInt16(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekUInt16LittleEndian();
            else
                return stream.PeekUInt16BigEndian();
        }

        /// <summary>
        /// Peek a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekUInt16BigEndian(this Stream stream)
        {
            ushort value = stream.ReadUInt16BigEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekUInt16LittleEndian(this Stream stream)
        {
            ushort value = stream.ReadUInt16LittleEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekWORD(this Stream stream)
            => stream.PeekUInt16();

        /// <summary>
        /// Peek a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekWORDBigEndian(this Stream stream)
            => stream.PeekUInt16BigEndian();

        /// <summary>
        /// Peek a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ushort PeekWORDLittleEndian(this Stream stream)
            => stream.PeekUInt16LittleEndian();

#if NET5_0_OR_GREATER
        /// <summary>
        /// Peek a Half from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Half PeekHalf(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekHalfLittleEndian();
            else
                return stream.PeekHalfBigEndian();
        }

        /// <summary>
        /// Peek a Half from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Half PeekHalfBigEndian(this Stream stream)
        {
            Half value = stream.ReadHalfBigEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Half from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Half PeekHalfLittleEndian(this Stream stream)
        {
            Half value = stream.ReadHalfLittleEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }
#endif

        /// <summary>
        /// Peek an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static int PeekInt32(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekInt32LittleEndian();
            else
                return stream.PeekInt32BigEndian();
        }

        /// <summary>
        /// Peek an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static int PeekInt32BigEndian(this Stream stream)
        {
            int value = stream.ReadInt32BigEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static int PeekInt32LittleEndian(this Stream stream)
        {
            int value = stream.ReadInt32LittleEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekUInt32(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekUInt32LittleEndian();
            else
                return stream.PeekUInt32BigEndian();
        }

        /// <summary>
        /// Peek a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekUInt32BigEndian(this Stream stream)
        {
            uint value = stream.ReadUInt32BigEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekUInt32LittleEndian(this Stream stream)
        {
            uint value = stream.ReadUInt32LittleEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekDWORD(this Stream stream)
            => stream.PeekUInt32();

        /// <summary>
        /// Peek a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekDWORDBigEndian(this Stream stream)
            => stream.PeekUInt32BigEndian();

        /// <summary>
        /// Peek a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static uint PeekDWORDLittleEndian(this Stream stream)
            => stream.PeekUInt32LittleEndian();

        /// <summary>
        /// Peek a Single from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static float PeekSingle(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekSingleLittleEndian();
            else
                return stream.PeekSingleBigEndian();
        }

        /// <summary>
        /// Peek a Single from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static float PeekSingleBigEndian(this Stream stream)
        {
            float value = stream.ReadSingleBigEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Single from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static float PeekSingleLittleEndian(this Stream stream)
        {
            float value = stream.ReadSingleLittleEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static long PeekInt64(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekInt64LittleEndian();
            else
                return stream.PeekInt64BigEndian();
        }

        /// <summary>
        /// Peek an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static long PeekInt64BigEndian(this Stream stream)
        {
            long value = stream.ReadInt64BigEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static long PeekInt64LittleEndian(this Stream stream)
        {
            long value = stream.ReadInt64LittleEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekUInt64(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekUInt64LittleEndian();
            else
                return stream.PeekUInt64BigEndian();
        }

        /// <summary>
        /// Peek a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekUInt64BigEndian(this Stream stream)
        {
            ulong value = stream.ReadUInt64BigEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekUInt64LittleEndian(this Stream stream)
        {
            ulong value = stream.ReadUInt64LittleEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekQWORD(this Stream stream)
            => stream.PeekUInt64();

        /// <summary>
        /// Peek a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekQWORDBigEndian(this Stream stream)
            => stream.PeekUInt64BigEndian();

        /// <summary>
        /// Peek a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static ulong PeekQWORDLittleEndian(this Stream stream)
            => stream.PeekUInt64LittleEndian();

        /// <summary>
        /// Peek a Double from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static double PeekDouble(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekDoubleLittleEndian();
            else
                return stream.PeekDoubleBigEndian();
        }

        /// <summary>
        /// Peek a Double from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static double PeekDoubleBigEndian(this Stream stream)
        {
            double value = stream.ReadDoubleBigEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Double from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static double PeekDoubleLittleEndian(this Stream stream)
        {
            double value = stream.ReadDoubleLittleEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Guid from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Guid PeekGuid(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekGuidLittleEndian();
            else
                return stream.PeekGuidBigEndian();
        }

        /// <summary>
        /// Peek a Guid from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Guid PeekGuidBigEndian(this Stream stream)
        {
            Guid value = stream.ReadGuidBigEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Guid from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Guid PeekGuidLittleEndian(this Stream stream)
        {
            Guid value = stream.ReadGuidLittleEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Peek an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int128 PeekInt128(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekInt128LittleEndian();
            else
                return stream.PeekInt128BigEndian();
        }

        /// <summary>
        /// Peek an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int128 PeekInt128BigEndian(this Stream stream)
        {
            Int128 value = stream.ReadInt128BigEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int128 PeekInt128LittleEndian(this Stream stream)
        {
            Int128 value = stream.ReadInt128LittleEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt128 PeekUInt128(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekUInt128LittleEndian();
            else
                return stream.PeekUInt128BigEndian();
        }

        /// <summary>
        /// Peek a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt128 PeekUInt128BigEndian(this Stream stream)
        {
            UInt128 value = stream.ReadUInt128BigEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt128 PeekUInt128LittleEndian(this Stream stream)
        {
            UInt128 value = stream.ReadUInt128LittleEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }
#endif

        /// <summary>
        /// Peek a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static decimal PeekDecimal(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekDecimalLittleEndian();
            else
                return stream.PeekDecimalBigEndian();
        }

        /// <summary>
        /// Peek a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static decimal PeekDecimalBigEndian(this Stream stream)
        {
            decimal value = stream.ReadDecimalBigEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static decimal PeekDecimalLittleEndian(this Stream stream)
        {
            decimal value = stream.ReadDecimalLittleEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        #endregion

        #region Try Read Numeric

        /// <summary>
        /// Read a UInt8 from the stream
        /// </summary>
        public static bool TryReadByteValue(this Stream stream, out byte value)
        {
            if (stream.Position > stream.Length - 1)
            {
                value = default;
                return false;
            }

            value = stream.ReadByteValue();
            return true;
        }

        /// <summary>
        /// Read a UInt8[] from the stream
        /// </summary>
        public static bool TryReadBytes(this Stream stream, int count, out byte[] value)
        {
            if (stream.Position > stream.Length - count)
            {
                value = [];
                return false;
            }

            value = stream.ReadBytes(count);
            return true;
        }

        /// <summary>
        /// Read an Int8 from the stream
        /// </summary>
        public static bool TryReadSByte(this Stream stream, out sbyte value)
        {
            if (stream.Position > stream.Length - 1)
            {
                value = default;
                return false;
            }

            value = stream.ReadSByte();
            return true;
        }

        /// <summary>
        /// Read a Char from the stream
        /// </summary>
        public static bool TryReadChar(this Stream stream, out char value)
        {
            if (stream.Position > stream.Length - 1)
            {
                value = default;
                return false;
            }

            value = stream.ReadChar();
            return true;
        }

        /// <summary>
        /// Read an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt16(this Stream stream, out short value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadInt16LittleEndian(out value);
            else
                return stream.TryReadInt16BigEndian(out value);
        }

        /// <summary>
        /// Read an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt16BigEndian(this Stream stream, out short value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt16BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int16 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt16LittleEndian(this Stream stream, out short value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt16LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt16(this Stream stream, out ushort value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadUInt16LittleEndian(out value);
            else
                return stream.TryReadUInt16BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt16BigEndian(this Stream stream, out ushort value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt16BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt16LittleEndian(this Stream stream, out ushort value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt16LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadWORD(this Stream stream, out ushort value)
            => stream.TryReadUInt16(out value);

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadWORDBigEndian(this Stream stream, out ushort value)
            => stream.TryReadUInt16BigEndian(out value);

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadWORDLittleEndian(this Stream stream, out ushort value)
            => stream.TryReadUInt16LittleEndian(out value);

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a Half from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadHalf(this Stream stream, out Half value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadHalfLittleEndian(out value);
            else
                return stream.TryReadHalfBigEndian(out value);
        }

        /// <summary>
        /// Read a Half from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadHalfBigEndian(this Stream stream, out Half value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default;
                return false;
            }

            value = stream.ReadHalfBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Half from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadHalfLittleEndian(this Stream stream, out Half value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default;
                return false;
            }

            value = stream.ReadHalfLittleEndian();
            return true;
        }
#endif

        /// <summary>
        /// Read an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt32(this Stream stream, out int value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadInt32LittleEndian(out value);
            else
                return stream.TryReadInt32BigEndian(out value);
        }

        /// <summary>
        /// Read an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt32BigEndian(this Stream stream, out int value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt32BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int32 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt32LittleEndian(this Stream stream, out int value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt32LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt32(this Stream stream, out uint value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadUInt32LittleEndian(out value);
            else
                return stream.TryReadUInt32BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt32BigEndian(this Stream stream, out uint value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt32BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt32LittleEndian(this Stream stream, out uint value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt32LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDWORD(this Stream stream, out uint value)
            => stream.TryReadUInt32(out value);

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDWORDBigEndian(this Stream stream, out uint value)
            => stream.TryReadUInt32BigEndian(out value);

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDWORDLittleEndian(this Stream stream, out uint value)
            => stream.TryReadUInt32LittleEndian(out value);

        /// <summary>
        /// Read a Single from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadSingle(this Stream stream, out float value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadSingleLittleEndian(out value);
            else
                return stream.TryReadSingleBigEndian(out value);
        }

        /// <summary>
        /// Read a Single from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadSingleBigEndian(this Stream stream, out float value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default;
                return false;
            }

            value = stream.ReadSingleBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Single from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadSingleLittleEndian(this Stream stream, out float value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default;
                return false;
            }

            value = stream.ReadSingleLittleEndian();
            return true;
        }

        /// <summary>
        /// Read an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt64(this Stream stream, out long value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadInt64LittleEndian(out value);
            else
                return stream.TryReadInt64BigEndian(out value);
        }

        /// <summary>
        /// Read an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt64BigEndian(this Stream stream, out long value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt64BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int64 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt64LittleEndian(this Stream stream, out long value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt64BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt64(this Stream stream, out ulong value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadUInt64LittleEndian(out value);
            else
                return stream.TryReadUInt64BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt64BigEndian(this Stream stream, out ulong value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt64BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt64LittleEndian(this Stream stream, out ulong value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt64LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadQWORD(this Stream stream, out ulong value)
            => stream.TryReadUInt64(out value);

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadQWORDBigEndian(this Stream stream, out ulong value)
            => stream.TryReadUInt64BigEndian(out value);

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadQWORDLittleEndian(this Stream stream, out ulong value)
            => stream.TryReadUInt64LittleEndian(out value);

        /// <summary>
        /// Read a Double from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDouble(this Stream stream, out double value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadDoubleLittleEndian(out value);
            else
                return stream.TryReadDoubleBigEndian(out value);
        }

        /// <summary>
        /// Read a Double from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDoubleBigEndian(this Stream stream, out double value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default;
                return false;
            }

            value = stream.ReadDoubleBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Double from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDoubleLittleEndian(this Stream stream, out double value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default;
                return false;
            }

            value = stream.ReadDoubleLittleEndian();
            return true;
        }

        /// <summary>
        /// Read a Guid from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadGuid(this Stream stream, out Guid value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadGuidLittleEndian(out value);
            else
                return stream.TryReadGuidBigEndian(out value);
        }

        /// <summary>
        /// Read a Guid from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadGuidBigEndian(this Stream stream, out Guid value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadGuidBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Guid from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadGuidLittleEndian(this Stream stream, out Guid value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadGuidLittleEndian();
            return true;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Read an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt128(this Stream stream, out Int128 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadInt128LittleEndian(out value);
            else
                return stream.TryReadInt128BigEndian(out value);
        }

        /// <summary>
        /// Read an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt128BigEndian(this Stream stream, out Int128 value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt128BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int128 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt128LittleEndian(this Stream stream, out Int128 value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadInt128LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt128(this Stream stream, out UInt128 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadUInt128LittleEndian(out value);
            else
                return stream.TryReadUInt128BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt128BigEndian(this Stream stream, out UInt128 value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt128BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt128 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt128LittleEndian(this Stream stream, out UInt128 value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadUInt128LittleEndian();
            return true;
        }
#endif

        /// <summary>
        /// Read a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDecimal(this Stream stream, out decimal value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadDecimalLittleEndian(out value);
            else
                return stream.TryReadDecimalBigEndian(out value);
        }

        /// <summary>
        /// Read a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDecimalBigEndian(this Stream stream, out decimal value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadDecimalBigEndian();
            return true;
        }

        /// <summary>
        /// Read a Decimal from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDecimalLittleEndian(this Stream stream, out decimal value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default;
                return false;
            }

            value = stream.ReadDecimalLittleEndian();
            return true;
        }

        #endregion

        #region Read Null Terminated String

        /// <summary>
        /// Read a null-terminated string from the stream
        /// </summary>
        public static string? ReadNullTerminatedString(this Stream stream, Encoding encoding)
        {
            // Short-circuit to explicit implementations
            if (encoding.CodePage == Encoding.ASCII.CodePage)
                return stream.ReadNullTerminatedAnsiString();
#if NET5_0_OR_GREATER
            else if (encoding.CodePage == Encoding.Latin1.CodePage)
                return stream.ReadNullTerminatedLatin1String();
#endif
            else if (encoding.CodePage == Encoding.UTF8.CodePage)
                return stream.ReadNullTerminatedUTF8String();
            else if (encoding.CodePage == Encoding.Unicode.CodePage)
                return stream.ReadNullTerminatedUnicodeString();
            else if (encoding.CodePage == Encoding.BigEndianUnicode.CodePage)
                return stream.ReadNullTerminatedBigEndianUnicodeString();
            else if (encoding.CodePage == Encoding.UTF32.CodePage)
                return stream.ReadNullTerminatedUTF32String();

            if (stream.Position >= stream.Length)
                return null;

            List<byte> buffer = [];
            while (stream.Position < stream.Length)
            {
                byte ch = stream.ReadByteValue();
                if (ch == '\0')
                    break;

                buffer.Add(ch);
            }

            return encoding.GetString([.. buffer]);
        }

        /// <summary>
        /// Read a null-terminated ASCII string from the stream
        /// </summary>
        public static string? ReadNullTerminatedAnsiString(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(stream);
            return Encoding.ASCII.GetString(buffer);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a null-terminated Latin1 string from the stream
        /// </summary>
        public static string? ReadNullTerminatedLatin1String(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(stream);
            return Encoding.Latin1.GetString(buffer);
        }
#endif

        /// <summary>
        /// Read a null-terminated UTF-8 string from the stream
        /// </summary>
        public static string? ReadNullTerminatedUTF8String(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(stream);
            return Encoding.UTF8.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-16 (Unicode) string from the stream
        /// </summary>
        public static string? ReadNullTerminatedUnicodeString(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte[] buffer = ReadUntilNull2Byte(stream);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-16 (Unicode) string from the stream
        /// </summary>
        public static string? ReadNullTerminatedBigEndianUnicodeString(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte[] buffer = ReadUntilNull2Byte(stream);
            return Encoding.BigEndianUnicode.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-32 string from the stream
        /// </summary>
        public static string? ReadNullTerminatedUTF32String(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte[] buffer = ReadUntilNull4Byte(stream);
            return Encoding.UTF32.GetString(buffer);
        }

        #endregion

        #region Read Prefixed String

        /// <summary>
        /// Read a byte-prefixed ASCII string from the stream
        /// </summary>
        public static string? ReadPrefixedAnsiString(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte size = stream.ReadByteValue();
            if (stream.Position + size > stream.Length)
                return null;

            byte[] buffer = stream.ReadBytes(size);
            return Encoding.ASCII.GetString(buffer);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a byte-prefixed Latin1 string from the stream
        /// </summary>
        public static string? ReadPrefixedLatin1String(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            byte size = stream.ReadByteValue();
            if (stream.Position + size > stream.Length)
                return null;

            byte[] buffer = stream.ReadBytes(size);
            return Encoding.Latin1.GetString(buffer);
        }
#endif

        /// <summary>
        /// Read a ushort-prefixed Unicode string from the stream
        /// </summary>
        public static string? ReadPrefixedUnicodeString(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            ushort size = stream.ReadUInt16LittleEndian();
            if (stream.Position + (size * 2) > stream.Length)
                return null;

            byte[] buffer = stream.ReadBytes(size * 2);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Read a ushort-prefixed Unicode string from the stream
        /// </summary>
        public static string? ReadPrefixedBigEndianUnicodeString(this Stream stream)
        {
            if (stream.Position >= stream.Length)
                return null;

            ushort size = stream.ReadUInt16BigEndian();
            if (stream.Position + (size * 2) > stream.Length)
                return null;

            byte[] buffer = stream.ReadBytes(size * 2);
            return Encoding.BigEndianUnicode.GetString(buffer);
        }

        #endregion

        #region Read All Strings

        /// <summary>
        /// Read string data from a Stream
        /// </summary>
        /// <param name="charLimit">Number of characters needed to be a valid string, default 5</param>
        /// <param name="position">Position in the source to read from</param>
        /// <param name="length">Length of the requested data</param>
        /// <returns>String list containing the requested data, null on error</returns>
#if NET5_0_OR_GREATER
        /// <remarks>This reads both Latin1 and UTF-16 strings from the input data</remarks>
#else
        /// <remarks>This reads both ASCII and UTF-16 strings from the input data</remarks>
#endif
        public static List<string>? ReadStringsFrom(this Stream? input, int position, int length, int charLimit = 5)
        {
            // Read the data as a byte array first
            byte[]? data = input.ReadFrom(position, length, retainPosition: true);
            if (data is null)
                return null;

            return data.ReadStringsFrom(charLimit);
        }

        #endregion

        #region Read Helpers

        /// <summary>
        /// Read bytes until a 1-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull1Byte(Stream stream)
        {
            var bytes = new List<byte>();
            while (stream.Position < stream.Length)
            {
                byte next = stream.ReadByteValue();
                if (next == 0x00)
                    break;

                bytes.Add(next);
            }

            return [.. bytes];
        }

        /// <summary>
        /// Read bytes until a 2-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull2Byte(Stream stream)
        {
            var bytes = new List<byte>();
            while (stream.Position < stream.Length)
            {
                ushort next = stream.ReadUInt16();
                if (next == 0x0000)
                    break;

                bytes.AddRange(BitConverter.GetBytes(next));
            }

            return [.. bytes];
        }

        /// <summary>
        /// Read bytes until a 4-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull4Byte(Stream stream)
        {
            var bytes = new List<byte>();
            while (stream.Position < stream.Length)
            {
                uint next = stream.ReadUInt32();
                if (next == 0x00000000)
                    break;

                bytes.AddRange(BitConverter.GetBytes(next));
            }

            return [.. bytes];
        }

        #endregion
    }
}
