using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SabreTools.IO.Extensions
{
    /// <summary>
    /// Extensions for byte arrays
    /// </summary>
    public static class ByteArrayReaderExtensions
    {
        #region Read Numeric

        /// <summary>
        /// Read a UInt8 and increment the pointer to an array
        /// </summary>
        public static byte ReadByte(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 1);
            return buffer[0];
        }

        /// <summary>
        /// Read a UInt8 and increment the pointer to an array
        /// </summary>
        public static byte ReadByteValue(this byte[] content, ref int offset)
            => content.ReadByte(ref offset);

        /// <summary>
        /// Read a UInt8[] and increment the pointer to an array
        /// </summary>
        public static byte[] ReadBytes(this byte[] content, ref int offset, int count)
            => ReadExactlyToBuffer(content, ref offset, count);

        /// <summary>
        /// Read an Int8 and increment the pointer to an array
        /// </summary>
        public static sbyte ReadSByte(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 1);
            return (sbyte)buffer[0];
        }

        /// <summary>
        /// Read a Char and increment the pointer to an array
        /// </summary>
        public static char ReadChar(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 1);
            return (char)buffer[0];
        }

        /// <summary>
        /// Read an Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static short ReadInt16(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadInt16LittleEndian(ref offset);
            else
                return content.ReadInt16BigEndian(ref offset);
        }

        /// <summary>
        /// Read an Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static short ReadInt16BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 2);
            return buffer.ToInt16BigEndian();
        }

        /// <summary>
        /// Read an Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static short ReadInt16LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 2);
            return buffer.ToInt16LittleEndian();
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ushort ReadUInt16(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadUInt16LittleEndian(ref offset);
            else
                return content.ReadUInt16BigEndian(ref offset);
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort ReadUInt16BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 2);
            return buffer.ToUInt16BigEndian();
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort ReadUInt16LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 2);
            return buffer.ToUInt16LittleEndian();
        }

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ushort ReadWORD(this byte[] content, ref int offset)
            => content.ReadUInt16(ref offset);

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort ReadWORDBigEndian(this byte[] content, ref int offset)
            => content.ReadUInt16BigEndian(ref offset);

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort ReadWORDLittleEndian(this byte[] content, ref int offset)
            => content.ReadUInt16LittleEndian(ref offset);

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a Half and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Half ReadHalf(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadHalfLittleEndian(ref offset);
            else
                return content.ReadHalfBigEndian(ref offset);
        }

        /// <summary>
        /// Read a Half and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Half ReadHalfBigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 2);
            return buffer.ToHalfBigEndian();
        }

        /// <summary>
        /// Read a Half and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Half ReadHalfLittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 2);
            return buffer.ToHalfLittleEndian();
        }
#endif

        /// <summary>
        /// Read an Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static int ReadInt32(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadInt32LittleEndian(ref offset);
            else
                return content.ReadInt32BigEndian(ref offset);
        }

        /// <summary>
        /// Read an Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static int ReadInt32BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 4);
            return buffer.ToInt32BigEndian();
        }

        /// <summary>
        /// Read an Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static int ReadInt32LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 4);
            return buffer.ToInt32LittleEndian();
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static uint ReadUInt32(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadUInt32LittleEndian(ref offset);
            else
                return content.ReadUInt32BigEndian(ref offset);
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint ReadUInt32BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 4);
            return buffer.ToUInt32BigEndian();
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint ReadUInt32LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 4);
            return buffer.ToUInt32LittleEndian();
        }

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static uint ReadDWORD(this byte[] content, ref int offset)
            => content.ReadUInt32(ref offset);

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint ReadDWORDBigEndian(this byte[] content, ref int offset)
            => content.ReadUInt32BigEndian(ref offset);

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint ReadDWORDLittleEndian(this byte[] content, ref int offset)
            => content.ReadUInt32LittleEndian(ref offset);

        /// <summary>
        /// Read a Single and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static float ReadSingle(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadSingleLittleEndian(ref offset);
            else
                return content.ReadSingleBigEndian(ref offset);
        }

        /// <summary>
        /// Read a Single and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static float ReadSingleBigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 4);
            return buffer.ToSingleBigEndian();
        }

        /// <summary>
        /// Read a Single and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static float ReadSingleLittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 4);
            return buffer.ToSingleLittleEndian();
        }

        /// <summary>
        /// Read an Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static long ReadInt64(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadInt64LittleEndian(ref offset);
            else
                return content.ReadInt64BigEndian(ref offset);
        }

        /// <summary>
        /// Read an Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static long ReadInt64BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 8);
            return buffer.ToInt64BigEndian();
        }

        /// <summary>
        /// Read an Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static long ReadInt64LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 8);
            return buffer.ToInt64LittleEndian();
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong ReadUInt64(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadUInt64LittleEndian(ref offset);
            else
                return content.ReadUInt64BigEndian(ref offset);
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong ReadUInt64BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 8);
            return buffer.ToUInt64BigEndian();
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong ReadUInt64LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 8);
            return buffer.ToUInt64LittleEndian();
        }

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong ReadQWORD(this byte[] content, ref int offset)
            => content.ReadUInt64(ref offset);

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong ReadQWORDBigEndian(this byte[] content, ref int offset)
            => content.ReadUInt64BigEndian(ref offset);

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong ReadQWORDLittleEndian(this byte[] content, ref int offset)
            => content.ReadUInt64LittleEndian(ref offset);

        /// <summary>
        /// Read a Double and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static double ReadDouble(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadDoubleLittleEndian(ref offset);
            else
                return content.ReadDoubleBigEndian(ref offset);
        }

        /// <summary>
        /// Read a Double and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static double ReadDoubleBigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 8);
            return buffer.ToDoubleBigEndian();
        }

        /// <summary>
        /// Read a Double and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static double ReadDoubleLittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 8);
            return buffer.ToDoubleLittleEndian();
        }

        /// <summary>
        /// Read a Guid and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Guid ReadGuid(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadGuidLittleEndian(ref offset);
            else
                return content.ReadGuidBigEndian(ref offset);
        }

        /// <summary>
        /// Read a Guid and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Guid ReadGuidBigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToGuidBigEndian();
        }

        /// <summary>
        /// Read a Guid and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Guid ReadGuidLittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToGuidLittleEndian();
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Read an Int128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int128 ReadInt128(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadInt128LittleEndian(ref offset);
            else
                return content.ReadInt128BigEndian(ref offset);
        }

        /// <summary>
        /// Read an Int128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int128 ReadInt128BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToInt128BigEndian();
        }

        /// <summary>
        /// Read an Int128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int128 ReadInt128LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToInt128LittleEndian();
        }

        /// <summary>
        /// Read a UInt128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt128 ReadUInt128(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadUInt128LittleEndian(ref offset);
            else
                return content.ReadUInt128BigEndian(ref offset);
        }

        /// <summary>
        /// Read a UInt128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt128 ReadUInt128BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToUInt128BigEndian();
        }

        /// <summary>
        /// Read a UInt128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt128 ReadUInt128LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToUInt128LittleEndian();
        }
#endif

        /// <summary>
        /// Read a Decimal and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static decimal ReadDecimal(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadDecimalLittleEndian(ref offset);
            else
                return content.ReadDecimalBigEndian(ref offset);
        }

        /// <summary>
        /// Read a Decimal and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static decimal ReadDecimalBigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToDecimalBigEndian();
        }

        /// <summary>
        /// Read a Decimal and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static decimal ReadDecimalLittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 16);
            return buffer.ToDecimalLittleEndian();
        }

        /// <summary>
        /// Read a number of bytes from the byte array to a buffer
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown if <paramref name="offset"/> or <paramref name="length"/>
        /// is an invalid value.
        /// </exception>
        /// <exception cref="EndOfStreamException">
        /// Thrown if the requested <paramref name="offset"/> and
        /// <paramref name="length"/> is greater than <paramref name="content"/>
        /// length.
        /// </exception>
        private static byte[] ReadExactlyToBuffer(byte[] content, ref int offset, int length)
        {
            // If we have an invalid length
            if (length < 0)
                throw new ArgumentOutOfRangeException($"{nameof(length)} must be 0 or a positive value, {length} requested");

            // Handle the 0-byte case
            if (length == 0)
                return [];

            // If we have an invalid offset
            if (offset < 0 || offset >= content.Length)
                throw new ArgumentOutOfRangeException($"{nameof(offset)} must be between 0 and {content.Length}, {offset} provided");

            // If there are not enough bytes
            if (offset + length > content.Length)
                throw new EndOfStreamException($"Requested to read {length} bytes from {nameof(content)}, {content.Length - offset} returned");

            // Handle the general case, forcing a read of the correct length
            byte[] buffer = new byte[length];
            Array.Copy(content, offset, buffer, 0, length);
            offset += length;

            return buffer;
        }

        #endregion

        #region Peek Numeric

        /// <summary>
        /// Peek a UInt8 without incrementing the pointer to an array
        /// </summary>
        public static byte PeekByte(this byte[] content, ref int offset)
        {
            byte value = content.ReadByte(ref offset);
            offset -= 1;
            return value;
        }

        /// <summary>
        /// Peek a UInt8 without incrementing the pointer to an array
        /// </summary>
        public static byte PeekByteValue(this byte[] content, ref int offset)
            => content.PeekByte(ref offset);

        /// <summary>
        /// Peek a UInt8[] without incrementing the pointer to an array
        /// </summary>
        public static byte[] PeekBytes(this byte[] content, ref int offset, int count)
        {
            byte[] value = content.ReadBytes(ref offset, count);
            offset -= count;
            return value;
        }

        /// <summary>
        /// Peek an Int8 without incrementing the pointer to an array
        /// </summary>
        public static sbyte PeekSByte(this byte[] content, ref int offset)
        {
            sbyte value = content.ReadSByte(ref offset);
            offset -= 1;
            return value;
        }

        /// <summary>
        /// Peek a Char without incrementing the pointer to an array
        /// </summary>
        public static char PeekChar(this byte[] content, ref int offset)
        {
            char value = content.ReadChar(ref offset);
            offset -= 1;
            return value;
        }

        /// <summary>
        /// Peek an Int16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static short PeekInt16(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekInt16LittleEndian(ref offset);
            else
                return content.PeekInt16BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an Int16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static short PeekInt16BigEndian(this byte[] content, ref int offset)
        {
            short value = content.ReadInt16BigEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek an Int16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static short PeekInt16LittleEndian(this byte[] content, ref int offset)
        {
            short value = content.ReadInt16LittleEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek a UInt16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ushort PeekUInt16(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekUInt16LittleEndian(ref offset);
            else
                return content.PeekUInt16BigEndian(ref offset);
        }

        /// <summary>
        /// Peek a UInt16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort PeekUInt16BigEndian(this byte[] content, ref int offset)
        {
            ushort value = content.ReadUInt16BigEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek a UInt16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort PeekUInt16LittleEndian(this byte[] content, ref int offset)
        {
            ushort value = content.ReadUInt16LittleEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek a WORD (2-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ushort PeekWORD(this byte[] content, ref int offset)
            => content.PeekUInt16(ref offset);

        /// <summary>
        /// Peek a WORD (2-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ushort PeekWORDBigEndian(this byte[] content, ref int offset)
            => content.PeekUInt16BigEndian(ref offset);

        /// <summary>
        /// Peek a WORD (2-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ushort PeekWORDLittleEndian(this byte[] content, ref int offset)
            => content.PeekUInt16LittleEndian(ref offset);

#if NET5_0_OR_GREATER
        /// <summary>
        /// Peek a Half without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Half PeekHalf(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekHalfLittleEndian(ref offset);
            else
                return content.PeekHalfBigEndian(ref offset);
        }

        /// <summary>
        /// Peek a Half without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Half PeekHalfBigEndian(this byte[] content, ref int offset)
        {
            Half value = content.ReadHalfBigEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek a Half without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Half PeekHalfLittleEndian(this byte[] content, ref int offset)
        {
            Half value = content.ReadHalfLittleEndian(ref offset);
            offset -= 2;
            return value;
        }
#endif

        /// <summary>
        /// Peek an Int32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static int PeekInt32(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekInt32LittleEndian(ref offset);
            else
                return content.PeekInt32BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an Int32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static int PeekInt32BigEndian(this byte[] content, ref int offset)
        {
            int value = content.ReadInt32BigEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek an Int32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static int PeekInt32LittleEndian(this byte[] content, ref int offset)
        {
            int value = content.ReadInt32LittleEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek a UInt32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static uint PeekUInt32(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekUInt32LittleEndian(ref offset);
            else
                return content.PeekUInt32BigEndian(ref offset);
        }

        /// <summary>
        /// Peek a UInt32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint PeekUInt32BigEndian(this byte[] content, ref int offset)
        {
            uint value = content.ReadUInt32BigEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek a UInt32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint PeekUInt32LittleEndian(this byte[] content, ref int offset)
        {
            uint value = content.ReadUInt32LittleEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek a DWORD (4-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static uint PeekDWORD(this byte[] content, ref int offset)
            => content.PeekUInt32(ref offset);

        /// <summary>
        /// Peek a DWORD (4-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static uint PeekDWORDBigEndian(this byte[] content, ref int offset)
            => content.PeekUInt32BigEndian(ref offset);

        /// <summary>
        /// Peek a DWORD (4-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static uint PeekDWORDLittleEndian(this byte[] content, ref int offset)
            => content.PeekUInt32LittleEndian(ref offset);

        /// <summary>
        /// Peek a Single without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static float PeekSingle(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekSingleLittleEndian(ref offset);
            else
                return content.PeekSingleBigEndian(ref offset);
        }

        /// <summary>
        /// Peek a Single without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static float PeekSingleBigEndian(this byte[] content, ref int offset)
        {
            float value = content.ReadSingleBigEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek a Single without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static float PeekSingleLittleEndian(this byte[] content, ref int offset)
        {
            float value = content.ReadSingleLittleEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek an Int64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static long PeekInt64(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekInt64LittleEndian(ref offset);
            else
                return content.PeekInt64BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an Int64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static long PeekInt64BigEndian(this byte[] content, ref int offset)
        {
            long value = content.ReadInt64BigEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek an Int64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static long PeekInt64LittleEndian(this byte[] content, ref int offset)
        {
            long value = content.ReadInt64LittleEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a UInt64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong PeekUInt64(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekUInt64LittleEndian(ref offset);
            else
                return content.PeekUInt64BigEndian(ref offset);
        }

        /// <summary>
        /// Peek a UInt64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong PeekUInt64BigEndian(this byte[] content, ref int offset)
        {
            ulong value = content.ReadUInt64BigEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a UInt64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong PeekUInt64LittleEndian(this byte[] content, ref int offset)
        {
            ulong value = content.ReadUInt64LittleEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a QWORD (8-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static ulong PeekQWORD(this byte[] content, ref int offset)
            => content.PeekUInt64(ref offset);

        /// <summary>
        /// Peek a QWORD (8-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static ulong PeekQWORDBigEndian(this byte[] content, ref int offset)
            => content.PeekUInt64BigEndian(ref offset);

        /// <summary>
        /// Peek a QWORD (8-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static ulong PeekQWORDLittleEndian(this byte[] content, ref int offset)
            => content.PeekUInt64LittleEndian(ref offset);

        /// <summary>
        /// Peek a Double without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static double PeekDouble(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekDoubleLittleEndian(ref offset);
            else
                return content.PeekDoubleBigEndian(ref offset);
        }

        /// <summary>
        /// Peek a Double without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static double PeekDoubleBigEndian(this byte[] content, ref int offset)
        {
            double value = content.ReadDoubleBigEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a Double without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static double PeekDoubleLittleEndian(this byte[] content, ref int offset)
        {
            double value = content.ReadDoubleLittleEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a Guid without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Guid PeekGuid(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekGuidLittleEndian(ref offset);
            else
                return content.PeekGuidBigEndian(ref offset);
        }

        /// <summary>
        /// Peek a Guid without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Guid PeekGuidBigEndian(this byte[] content, ref int offset)
        {
            Guid value = content.ReadGuidBigEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek a Guid without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Guid PeekGuidLittleEndian(this byte[] content, ref int offset)
        {
            Guid value = content.ReadGuidLittleEndian(ref offset);
            offset -= 16;
            return value;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Peek an Int128 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int128 PeekInt128(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekInt128LittleEndian(ref offset);
            else
                return content.PeekInt128BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an Int128 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int128 PeekInt128BigEndian(this byte[] content, ref int offset)
        {
            Int128 value = content.ReadInt128BigEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek an Int128 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int128 PeekInt128LittleEndian(this byte[] content, ref int offset)
        {
            Int128 value = content.ReadInt128LittleEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek a UInt128 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt128 PeekUInt128(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekUInt128LittleEndian(ref offset);
            else
                return content.PeekUInt128BigEndian(ref offset);
        }

        /// <summary>
        /// Peek a UInt128 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt128 PeekUInt128BigEndian(this byte[] content, ref int offset)
        {
            UInt128 value = content.ReadUInt128BigEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek a UInt128 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt128 PeekUInt128LittleEndian(this byte[] content, ref int offset)
        {
            UInt128 value = content.ReadUInt128LittleEndian(ref offset);
            offset -= 16;
            return value;
        }
#endif

        /// <summary>
        /// Peek a Decimal without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static decimal PeekDecimal(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekDecimalLittleEndian(ref offset);
            else
                return content.PeekDecimalBigEndian(ref offset);
        }

        /// <summary>
        /// Peek a Decimal without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static decimal PeekDecimalBigEndian(this byte[] content, ref int offset)
        {
            decimal value = content.ReadDecimalBigEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek a Decimal without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static decimal PeekDecimalLittleEndian(this byte[] content, ref int offset)
        {
            decimal value = content.ReadDecimalLittleEndian(ref offset);
            offset -= 16;
            return value;
        }

        #endregion

        #region Try Read Numeric

        /// <summary>
        /// Read a UInt8 and increment the pointer to an array
        /// </summary>
        public static bool TryReadByte(this byte[] content, ref int offset, out byte value)
        {
            if (offset > content.Length - 1)
            {
                value = default;
                return false;
            }

            value = content.ReadByte(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt8 and increment the pointer to an array
        /// </summary>
        public static bool TryReadByteValue(this byte[] content, ref int offset, out byte value)
        {
            if (offset > content.Length - 1)
            {
                value = default;
                return false;
            }

            value = content.ReadByteValue(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt8[] and increment the pointer to an array
        /// </summary>
        public static bool TryReadBytes(this byte[] content, ref int offset, int count, out byte[] value)
        {
            if (offset > content.Length - count)
            {
                value = [];
                return false;
            }

            value = content.ReadBytes(ref offset, count);
            return true;
        }

        /// <summary>
        /// Read an Int8 and increment the pointer to an array
        /// </summary>
        public static bool TryReadSByte(this byte[] content, ref int offset, out sbyte value)
        {
            if (offset > content.Length - 1)
            {
                value = default;
                return false;
            }

            value = content.ReadSByte(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Char and increment the pointer to an array
        /// </summary>
        public static bool TryReadChar(this byte[] content, ref int offset, out char value)
        {
            if (offset > content.Length - 1)
            {
                value = default;
                return false;
            }

            value = content.ReadChar(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt16(this byte[] content, ref int offset, out short value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadInt16LittleEndian(ref offset, out value);
            else
                return content.TryReadInt16BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read an Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt16BigEndian(this byte[] content, ref int offset, out short value)
        {
            if (offset > content.Length - 2)
            {
                value = default;
                return false;
            }

            value = content.ReadInt16BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt16LittleEndian(this byte[] content, ref int offset, out short value)
        {
            if (offset > content.Length - 2)
            {
                value = default;
                return false;
            }

            value = content.ReadInt16LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt16(this byte[] content, ref int offset, out ushort value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadUInt16LittleEndian(ref offset, out value);
            else
                return content.TryReadUInt16BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt16BigEndian(this byte[] content, ref int offset, out ushort value)
        {
            if (offset > content.Length - 2)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt16BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt16LittleEndian(this byte[] content, ref int offset, out ushort value)
        {
            if (offset > content.Length - 2)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt16LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadWORD(this byte[] content, ref int offset, out ushort value)
            => content.TryReadUInt16(ref offset, out value);

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadWORDBigEndian(this byte[] content, ref int offset, out ushort value)
            => content.TryReadUInt16BigEndian(ref offset, out value);

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadWORDLittleEndian(this byte[] content, ref int offset, out ushort value)
            => content.TryReadUInt16LittleEndian(ref offset, out value);

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a Half and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadHalf(this byte[] content, ref int offset, out Half value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadHalfLittleEndian(ref offset, out value);
            else
                return content.TryReadHalfBigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a Half and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadHalfBigEndian(this byte[] content, ref int offset, out Half value)
        {
            if (offset > content.Length - 2)
            {
                value = default;
                return false;
            }

            value = content.ReadHalfBigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Half and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadHalfLittleEndian(this byte[] content, ref int offset, out Half value)
        {
            if (offset > content.Length - 2)
            {
                value = default;
                return false;
            }

            value = content.ReadHalfLittleEndian(ref offset);
            return true;
        }
#endif

        /// <summary>
        /// Read an Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt32(this byte[] content, ref int offset, out int value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadInt32LittleEndian(ref offset, out value);
            else
                return content.TryReadInt32BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read an Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt32BigEndian(this byte[] content, ref int offset, out int value)
        {
            if (offset > content.Length - 4)
            {
                value = default;
                return false;
            }

            value = content.ReadInt32BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt32LittleEndian(this byte[] content, ref int offset, out int value)
        {
            if (offset > content.Length - 4)
            {
                value = default;
                return false;
            }

            value = content.ReadInt32LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt32(this byte[] content, ref int offset, out uint value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadUInt32LittleEndian(ref offset, out value);
            else
                return content.TryReadUInt32BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt32BigEndian(this byte[] content, ref int offset, out uint value)
        {
            if (offset > content.Length - 4)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt32BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt32LittleEndian(this byte[] content, ref int offset, out uint value)
        {
            if (offset > content.Length - 4)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt32LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDWORD(this byte[] content, ref int offset, out uint value)
            => content.TryReadUInt32(ref offset, out value);

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDWORDBigEndian(this byte[] content, ref int offset, out uint value)
            => content.TryReadUInt32BigEndian(ref offset, out value);

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDWORDLittleEndian(this byte[] content, ref int offset, out uint value)
            => content.TryReadUInt32LittleEndian(ref offset, out value);

        /// <summary>
        /// Read a Single and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadSingle(this byte[] content, ref int offset, out float value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadSingleLittleEndian(ref offset, out value);
            else
                return content.TryReadSingleBigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a Single and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadSingleBigEndian(this byte[] content, ref int offset, out float value)
        {
            if (offset > content.Length - 4)
            {
                value = default;
                return false;
            }

            value = content.ReadSingleBigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Single and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadSingleLittleEndian(this byte[] content, ref int offset, out float value)
        {
            if (offset > content.Length - 4)
            {
                value = default;
                return false;
            }

            value = content.ReadSingleLittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt64(this byte[] content, ref int offset, out long value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadInt64LittleEndian(ref offset, out value);
            else
                return content.TryReadInt64BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read an Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt64BigEndian(this byte[] content, ref int offset, out long value)
        {
            if (offset > content.Length - 8)
            {
                value = default;
                return false;
            }

            value = content.ReadInt64BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt64LittleEndian(this byte[] content, ref int offset, out long value)
        {
            if (offset > content.Length - 8)
            {
                value = default;
                return false;
            }

            value = content.ReadInt64BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt64(this byte[] content, ref int offset, out ulong value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadUInt64LittleEndian(ref offset, out value);
            else
                return content.TryReadUInt64BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt64BigEndian(this byte[] content, ref int offset, out ulong value)
        {
            if (offset > content.Length - 8)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt64BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt64LittleEndian(this byte[] content, ref int offset, out ulong value)
        {
            if (offset > content.Length - 8)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt64LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadQWORD(this byte[] content, ref int offset, out ulong value)
            => content.TryReadUInt64(ref offset, out value);

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadQWORDBigEndian(this byte[] content, ref int offset, out ulong value)
            => content.TryReadUInt64BigEndian(ref offset, out value);

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadQWORDLittleEndian(this byte[] content, ref int offset, out ulong value)
            => content.TryReadUInt64LittleEndian(ref offset, out value);

        /// <summary>
        /// Read a Double and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDouble(this byte[] content, ref int offset, out double value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadDoubleLittleEndian(ref offset, out value);
            else
                return content.TryReadDoubleBigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a Double and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDoubleBigEndian(this byte[] content, ref int offset, out double value)
        {
            if (offset > content.Length - 8)
            {
                value = default;
                return false;
            }

            value = content.ReadDoubleBigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Double and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDoubleLittleEndian(this byte[] content, ref int offset, out double value)
        {
            if (offset > content.Length - 8)
            {
                value = default;
                return false;
            }

            value = content.ReadDoubleLittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Guid and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadGuid(this byte[] content, ref int offset, out Guid value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadGuidLittleEndian(ref offset, out value);
            else
                return content.TryReadGuidBigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a Guid and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadGuidBigEndian(this byte[] content, ref int offset, out Guid value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadGuidBigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Guid and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadGuidLittleEndian(this byte[] content, ref int offset, out Guid value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadGuidLittleEndian(ref offset);
            return true;
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Read an Int128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt128(this byte[] content, ref int offset, out Int128 value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadInt128LittleEndian(ref offset, out value);
            else
                return content.TryReadInt128BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read an Int128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt128BigEndian(this byte[] content, ref int offset, out Int128 value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadInt128BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt128LittleEndian(this byte[] content, ref int offset, out Int128 value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadInt128LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt128(this byte[] content, ref int offset, out UInt128 value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadUInt128LittleEndian(ref offset, out value);
            else
                return content.TryReadUInt128BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a UInt128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt128BigEndian(this byte[] content, ref int offset, out UInt128 value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt128BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt128 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt128LittleEndian(this byte[] content, ref int offset, out UInt128 value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadUInt128LittleEndian(ref offset);
            return true;
        }
#endif

        /// <summary>
        /// Read a Decimal and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadDecimal(this byte[] content, ref int offset, out decimal value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadDecimalLittleEndian(ref offset, out value);
            else
                return content.TryReadDecimalBigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a Decimal and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadDecimalBigEndian(this byte[] content, ref int offset, out decimal value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadDecimalBigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Decimal and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadDecimalLittleEndian(this byte[] content, ref int offset, out decimal value)
        {
            if (offset > content.Length - 16)
            {
                value = default;
                return false;
            }

            value = content.ReadDecimalLittleEndian(ref offset);
            return true;
        }

        #endregion

        #region Read Null Terminated String

        /// <summary>
        /// Read a null-terminated string from the array
        /// </summary>
        public static string? ReadNullTerminatedString(this byte[] content, ref int offset, Encoding encoding)
        {
            // Short-circuit to explicit implementations
            if (encoding.CodePage == Encoding.ASCII.CodePage)
                return content.ReadNullTerminatedAnsiString(ref offset);
#if NET5_0_OR_GREATER
            else if (encoding.CodePage == Encoding.Latin1.CodePage)
                return content.ReadNullTerminatedAnsiString(ref offset);
#endif
            else if (encoding.CodePage == Encoding.UTF8.CodePage)
                return content.ReadNullTerminatedUTF8String(ref offset);
            else if (encoding.CodePage == Encoding.Unicode.CodePage)
                return content.ReadNullTerminatedUnicodeString(ref offset);
            else if (encoding.CodePage == Encoding.BigEndianUnicode.CodePage)
                return content.ReadNullTerminatedBigEndianUnicodeString(ref offset);
            else if (encoding.CodePage == Encoding.UTF32.CodePage)
                return content.ReadNullTerminatedUTF32String(ref offset);

            if (offset >= content.Length)
                return null;

            List<byte> buffer = [];
            while (offset < content.Length)
            {
                byte ch = content.ReadByteValue(ref offset);
                if (ch == '\0')
                    break;

                buffer.Add(ch);
            }

            return encoding.GetString([.. buffer]);
        }

        /// <summary>
        /// Read a null-terminated ASCII string from the byte array
        /// </summary>
        public static string? ReadNullTerminatedAnsiString(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(content, ref offset);
            return Encoding.ASCII.GetString(buffer);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a null-terminated Latin1 string from the byte array
        /// </summary>
        public static string? ReadNullTerminatedLatin1String(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(content, ref offset);
            return Encoding.Latin1.GetString(buffer);
        }
#endif

        /// <summary>
        /// Read a null-terminated UTF-8 string from the byte array
        /// </summary>
        public static string? ReadNullTerminatedUTF8String(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte[] buffer = ReadUntilNull1Byte(content, ref offset);
            return Encoding.UTF8.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-16 (Unicode) string from the byte array
        /// </summary>
        public static string? ReadNullTerminatedUnicodeString(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte[] buffer = ReadUntilNull2Byte(content, ref offset);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-16 (Unicode) string from the byte array
        /// </summary>
        public static string? ReadNullTerminatedBigEndianUnicodeString(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte[] buffer = ReadUntilNull2Byte(content, ref offset);
            return Encoding.BigEndianUnicode.GetString(buffer);
        }

        /// <summary>
        /// Read a null-terminated UTF-32 string from the byte array
        /// </summary>
        public static string? ReadNullTerminatedUTF32String(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte[] buffer = ReadUntilNull4Byte(content, ref offset);
            return Encoding.UTF32.GetString(buffer);
        }

        #endregion

        #region Read Prefixed String

        /// <summary>
        /// Read a byte-prefixed ASCII string from the byte array
        /// </summary>
        public static string? ReadPrefixedAnsiString(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte size = content.ReadByteValue(ref offset);
            if (offset + size > content.Length)
                return null;

            byte[] buffer = content.ReadBytes(ref offset, size);
            return Encoding.ASCII.GetString(buffer);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Read a byte-prefixed Latin1 string from the byte array
        /// </summary>
        public static string? ReadPrefixedLatin1String(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            byte size = content.ReadByteValue(ref offset);
            if (offset + size > content.Length)
                return null;

            byte[] buffer = content.ReadBytes(ref offset, size);
            return Encoding.Latin1.GetString(buffer);
        }
#endif

        /// <summary>
        /// Read a ushort-prefixed Unicode string from the byte array
        /// </summary>
        public static string? ReadPrefixedUnicodeString(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            ushort size = content.ReadUInt16LittleEndian(ref offset);
            if (offset + (size * 2) > content.Length)
                return null;

            byte[] buffer = content.ReadBytes(ref offset, size * 2);
            return Encoding.Unicode.GetString(buffer);
        }

        /// <summary>
        /// Read a ushort-prefixed Unicode string from the byte array
        /// </summary>
        public static string? ReadPrefixedBigEndianUnicodeString(this byte[] content, ref int offset)
        {
            if (offset >= content.Length)
                return null;

            ushort size = content.ReadUInt16BigEndian(ref offset);
            if (offset + (size * 2) > content.Length)
                return null;

            byte[] buffer = content.ReadBytes(ref offset, size * 2);
            return Encoding.BigEndianUnicode.GetString(buffer);
        }

        #endregion

        #region Read All Strings

        /// <summary>
        /// Read string data from a byte array
        /// </summary>
        /// <param name="charLimit">Number of characters needed to be a valid string, default 5</param>
        /// <returns>String list containing the requested data, null on error</returns>
#if NET5_0_OR_GREATER
        /// <remarks>This reads both Latin1 and UTF-16 strings from the input data</remarks>
#else
        /// <remarks>This reads both ASCII and UTF-16 strings from the input data</remarks>
#endif
        public static List<string>? ReadStringsFrom(this byte[]? input, int charLimit = 5)
        {
            // Validate the data
            if (input is null || input.Length == 0)
                return null;

#if NET5_0_OR_GREATER
            // Check for Latin1 strings
            var asciiStrings = input.ReadStringsWithEncoding(charLimit, Encoding.Latin1);
#else
            // Check for ASCII strings
            var asciiStrings = input.ReadStringsWithEncoding(charLimit, Encoding.ASCII);
#endif

            // Check for Unicode strings
            // We are limiting the check for Unicode characters with a second byte of 0x00 for now
            var unicodeStrings = input.ReadStringsWithEncoding(charLimit, Encoding.Unicode);

            // Ignore duplicate strings across encodings
            List<string> sourceStrings = [.. asciiStrings, .. unicodeStrings];

            // Sort the strings and return
            sourceStrings.Sort();
            return sourceStrings;
        }

        /// <summary>
        /// Read string data from a byte array with an encoding
        /// </summary>
        /// <param name="bytes">Byte array representing the source data</param>
        /// <param name="charLimit">Number of characters needed to be a valid string</param>
        /// <param name="encoding">Character encoding to use for checking</param>
        /// <returns>String list containing the requested data, empty on error</returns>
        /// <remarks>Characters with the higher bytes set are unused</remarks>
#if NET20
        public static List<string> ReadStringsWithEncoding(this byte[]? bytes, int charLimit, Encoding encoding)
#else
        public static HashSet<string> ReadStringsWithEncoding(this byte[]? bytes, int charLimit, Encoding encoding)
#endif
        {
            if (bytes is null || bytes.Length == 0)
                return [];
            if (charLimit <= 0 || charLimit > bytes.Length)
                return [];

            // Short-circuit for some encoding types
            if (encoding.CodePage == Encoding.ASCII.CodePage)
                return bytes.ReadAsciiStrings(charLimit);
#if NET5_0_OR_GREATER
            else if (encoding.CodePage == Encoding.Latin1.CodePage)
                return bytes.ReadFixedWidthEncodingStrings(charLimit, Encoding.Latin1, 1);
#endif
            else if (encoding.IsSingleByte)
                return bytes.ReadFixedWidthEncodingStrings(charLimit, encoding, 1);
            else if (encoding.CodePage == Encoding.Unicode.CodePage)
                return bytes.ReadFixedWidthEncodingStrings(charLimit, Encoding.Unicode, 2);
            else if (encoding.CodePage == Encoding.BigEndianUnicode.CodePage)
                return bytes.ReadFixedWidthEncodingStrings(charLimit, Encoding.BigEndianUnicode, 2);
            else if (encoding.CodePage == Encoding.UTF32.CodePage)
                return bytes.ReadFixedWidthEncodingStrings(charLimit, Encoding.UTF32, 4);

            // Create the string set to return
#if NET20
            var strings = new List<string>();
#else
            var strings = new HashSet<string>();
#endif

            // Open the text reader with the correct encoding
            using var ms = new MemoryStream(bytes);
            using var reader = new StreamReader(ms, encoding);

            // Create a string builder for the loop
            var sb = new StringBuilder();

            // Check for strings
            long lastOffset = 0;
            while (!reader.EndOfStream)
            {
                // Read the next character from the stream
                char c = (char)reader.Read();

                // If the character is invalid
                if (char.IsControl(c) || (c & 0xFFFFFF00) != 0)
                {
                    // Seek to the end of the last found string
                    string str = sb.ToString();
                    lastOffset += encoding.GetByteCount(str) + 1;
                    ms.Seek(lastOffset, SeekOrigin.Begin);
                    reader.DiscardBufferedData();

                    // If there is no cached string
                    if (str.Length == 0)
                        continue;

                    // Add the string if long enough
                    if (str.Length >= charLimit)
                        strings.Add(str);

                    // Clear the builder and continue
#if NET20 || NET35
                    sb = new();
#else
                    sb.Clear();
#endif
                    continue;
                }

                // Otherwise, add the character to the builder and continue
                sb.Append(c);
            }

            // Handle any remaining data
            if (sb.Length >= charLimit)
                strings.Add(sb.ToString());

            return strings;
        }

        #endregion

        #region Read String Until Null Helpers

        /// <summary>
        /// Read bytes until a 1-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull1Byte(byte[] content, ref int offset)
        {
            var bytes = new List<byte>();
            while (offset < content.Length)
            {
                byte next = content.ReadByte(ref offset);
                if (next == 0x00)
                    break;

                bytes.Add(next);
            }

            return [.. bytes];
        }

        /// <summary>
        /// Read bytes until a 2-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull2Byte(byte[] content, ref int offset)
        {
            var bytes = new List<byte>();
            while (offset < content.Length)
            {
                ushort next = content.ReadUInt16(ref offset);
                if (next == 0x0000)
                    break;

                bytes.AddRange(BitConverter.GetBytes(next));
            }

            return [.. bytes];
        }

        /// <summary>
        /// Read bytes until a 4-byte null terminator is found
        /// </summary>
        private static byte[] ReadUntilNull4Byte(byte[] content, ref int offset)
        {
            var bytes = new List<byte>();
            while (offset < content.Length)
            {
                uint next = content.ReadUInt32(ref offset);
                if (next == 0x00000000)
                    break;

                bytes.AddRange(BitConverter.GetBytes(next));
            }

            return [.. bytes];
        }

        #endregion

        #region Read With Encoding Helpers

        /// <summary>
        /// Read string data from a byte array using an encoding with a fixed width
        /// </summary>
        /// <param name="bytes">Byte array representing the source data</param>
        /// <param name="charLimit">Number of characters needed to be a valid string</param>
        /// <param name="encoding">Character encoding to use for checking</param>
        /// <param name="width">Character width of the encoding</param>
        /// <returns>String list containing the requested data, empty on error</returns>
        /// <remarks>Characters with the higher bytes set are unused</remarks>
#if NET20
        private static List<string> ReadFixedWidthEncodingStrings(this byte[] bytes, int charLimit, Encoding encoding, int width)
#else
        private static HashSet<string> ReadFixedWidthEncodingStrings(this byte[] bytes, int charLimit, Encoding encoding, int width)
#endif
        {
            if (charLimit <= 0 || charLimit > bytes.Length)
                return [];

            // Create the string set to return
#if NET20
            var strings = new List<string>();
#else
            var strings = new HashSet<string>();
#endif

            // Create a string builder for the loop
            var sb = new StringBuilder();

            // Check for strings
            int offset = 0;
            while (offset <= bytes.Length - width)
            {
                // Read the next character from the stream
                char c = encoding.GetChars(bytes, offset, width)[0];
                offset += width;

                // If the character is invalid
                if (char.IsControl(c) || (c & 0xFFFFFF00) != 0)
                {
                    // Pretend only one byte was read
                    offset -= width - 1;

                    // If there is no cached string
                    if (sb.Length == 0)
                        continue;

                    // Add the string if long enough
                    if (sb.Length >= charLimit)
                        strings.Add(sb.ToString());

                    // Clear the builder and continue
#if NET20 || NET35
                    sb = new();
#else
                    sb.Clear();
#endif
                    continue;
                }

                // Otherwise, add the character to the builder and continue
                sb.Append(c);
            }

            // Handle any remaining data
            if (sb.Length >= charLimit)
                strings.Add(sb.ToString());

            return strings;
        }

        /// <summary>
        /// Read string data from a byte array using ASCII encoding
        /// </summary>
        /// <param name="bytes">Byte array representing the source data</param>
        /// <param name="charLimit">Number of characters needed to be a valid string</param>
        /// <returns>String list containing the requested data, empty on error</returns>
        /// <remarks>Handling for 7-bit ASCII needs to be done differently than other fixed-width encodings</remarks>
#if NET20
        private static List<string> ReadAsciiStrings(this byte[] bytes, int charLimit)
#else
        private static HashSet<string> ReadAsciiStrings(this byte[] bytes, int charLimit)
#endif
        {
            if (charLimit <= 0 || charLimit > bytes.Length)
                return [];

            // Create the string set to return
#if NET20
            var strings = new List<string>();
#else
            var strings = new HashSet<string>();
#endif

            // Create a string builder for the loop
            var sb = new StringBuilder();

            // Check for strings
            int offset = 0;
            while (offset < bytes.Length)
            {
                // Read the next character from the stream
                char c = bytes.ReadChar(ref offset);

                // If the character is invalid
                if (char.IsControl(c) || c > 0x7F)
                {
                    // If there is no cached string
                    if (sb.Length == 0)
                        continue;

                    // Add the string if long enough
                    if (sb.Length >= charLimit)
                        strings.Add(sb.ToString());

                    // Clear the builder and continue
#if NET20 || NET35
                    sb = new();
#else
                    sb.Clear();
#endif
                    continue;
                }

                // Otherwise, add the character to the builder and continue
                sb.Append(c);
            }

            // Handle any remaining data
            if (sb.Length >= charLimit)
                strings.Add(sb.ToString());

            return strings;
        }

        #endregion
    }
}
