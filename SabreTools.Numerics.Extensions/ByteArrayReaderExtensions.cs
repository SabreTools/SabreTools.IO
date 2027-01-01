using System;
using SabreTools.IO.Extensions;

namespace SabreTools.Numerics.Extensions
{
    /// <summary>
    /// Extensions for byte arrays
    /// </summary>
    public static class ByteArrayReaderExtensions
    {
        #region Exact Read

        /// <summary>
        /// Read a UInt8 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt8 ReadByteBothEndian(this byte[] content, ref int offset)
        {
            byte le = content.ReadByte(ref offset);
            byte be = content.ReadByte(ref offset);
            return new BothUInt8(le, be);
        }

        /// <summary>
        /// Read a Int8 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt8 ReadSByteBothEndian(this byte[] content, ref int offset)
        {
            sbyte le = content.ReadSByte(ref offset);
            sbyte be = content.ReadSByte(ref offset);
            return new BothInt8(le, be);
        }

        /// <summary>
        /// Read a Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt16 ReadInt16BothEndian(this byte[] content, ref int offset)
        {
            short le = content.ReadInt16LittleEndian(ref offset);
            short be = content.ReadInt16BigEndian(ref offset);
            return new BothInt16(le, be);
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 ReadUInt16BothEndian(this byte[] content, ref int offset)
        {
            ushort le = content.ReadUInt16LittleEndian(ref offset);
            ushort be = content.ReadUInt16BigEndian(ref offset);
            return new BothUInt16(le, be);
        }

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 ReadWORDBothEndian(this byte[] content, ref int offset)
            => content.ReadUInt16BothEndian(ref offset);

        /// <summary>
        /// Read an Int24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int24 ReadInt24(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadInt24LittleEndian(ref offset);
            else
                return content.ReadInt24BigEndian(ref offset);
        }

        /// <summary>
        /// Read an Int24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int24 ReadInt24BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 3);
            return buffer.ToInt24BigEndian();
        }

        /// <summary>
        /// Read an Int24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int24 ReadInt24LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 3);
            return buffer.ToInt24LittleEndian();
        }

        /// <summary>
        /// Read a UInt24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt24 ReadUInt24(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadUInt24LittleEndian(ref offset);
            else
                return content.ReadUInt24BigEndian(ref offset);
        }

        /// <summary>
        /// Read a UInt24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt24 ReadUInt24BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 3);
            return buffer.ToUInt24BigEndian();
        }

        /// <summary>
        /// Read a UInt24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt24 ReadUInt24LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 3);
            return buffer.ToUInt24LittleEndian();
        }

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
        /// Read a Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt32 ReadInt32BothEndian(this byte[] content, ref int offset)
        {
            int le = content.ReadInt32LittleEndian(ref offset);
            int be = content.ReadInt32BigEndian(ref offset);
            return new BothInt32(le, be);
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 ReadUInt32BothEndian(this byte[] content, ref int offset)
        {
            uint le = content.ReadUInt32LittleEndian(ref offset);
            uint be = content.ReadUInt32BigEndian(ref offset);
            return new BothUInt32(le, be);
        }

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 ReadDWORDBothEndian(this byte[] content, ref int offset)
            => content.ReadUInt32BothEndian(ref offset);

        /// <summary>
        /// Read an Int48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int48 ReadInt48(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadInt48LittleEndian(ref offset);
            else
                return content.ReadInt48BigEndian(ref offset);
        }

        /// <summary>
        /// Read an Int48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int48 ReadInt48BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 6);
            return buffer.ToInt48BigEndian();
        }

        /// <summary>
        /// Read an Int48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int48 ReadInt48LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 6);
            return buffer.ToInt48LittleEndian();
        }

        /// <summary>
        /// Read a UInt48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt48 ReadUInt48(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.ReadUInt48LittleEndian(ref offset);
            else
                return content.ReadUInt48BigEndian(ref offset);
        }

        /// <summary>
        /// Read an UInt48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt48 ReadUInt48BigEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 6);
            return buffer.ToUInt48BigEndian();
        }

        /// <summary>
        /// Read an UInt48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt48 ReadUInt48LittleEndian(this byte[] content, ref int offset)
        {
            byte[] buffer = ReadExactlyToBuffer(content, ref offset, 6);
            return buffer.ToUInt48LittleEndian();
        }

        /// <summary>
        /// Read a Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt64 ReadInt64BothEndian(this byte[] content, ref int offset)
        {
            long le = content.ReadInt64LittleEndian(ref offset);
            long be = content.ReadInt64BigEndian(ref offset);
            return new BothInt64(le, be);
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 ReadUInt64BothEndian(this byte[] content, ref int offset)
        {
            ulong le = content.ReadUInt64LittleEndian(ref offset);
            ulong be = content.ReadUInt64BigEndian(ref offset);
            return new BothUInt64(le, be);
        }

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 ReadQWORDBothEndian(this byte[] content, ref int offset)
            => content.ReadUInt64BothEndian(ref offset);

        /// <summary>
        /// Read a number of bytes from the byte array to a buffer
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown if <paramref name="offset"/> or <paramref name="length"/>
        /// is an invalid value.
        /// </exception>
        /// <exception cref="System.IO.EndOfStreamException">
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
                throw new System.IO.EndOfStreamException($"Requested to read {length} bytes from {nameof(content)}, {content.Length - offset} returned");

            // Handle the general case, forcing a read of the correct length
            byte[] buffer = new byte[length];
            Array.Copy(content, offset, buffer, 0, length);
            offset += length;

            return buffer;
        }

        #endregion

        #region Peek Read

        /// <summary>
        /// Peek a UInt8 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt8 PeekByteBothEndian(this byte[] content, ref int offset)
        {
            BothUInt8 value = content.ReadByteBothEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek a Int8 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt8 PeekSByteBothEndian(this byte[] content, ref int offset)
        {
            BothInt8 value = content.ReadSByteBothEndian(ref offset);
            offset -= 2;
            return value;
        }

        /// <summary>
        /// Peek a Int16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt16 PeekInt16BothEndian(this byte[] content, ref int offset)
        {
            BothInt16 value = content.ReadInt16BothEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek a UInt16 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 PeekUInt16BothEndian(this byte[] content, ref int offset)
        {
            BothUInt16 value = content.ReadUInt16BothEndian(ref offset);
            offset -= 4;
            return value;
        }

        /// <summary>
        /// Peek a WORD (2-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 PeekWORDBothEndian(this byte[] content, ref int offset)
            => content.PeekUInt16BothEndian(ref offset);

        /// <summary>
        /// Peek an Int24 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int24 PeekInt24(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekInt24LittleEndian(ref offset);
            else
                return content.PeekInt24BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an Int24 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int24 PeekInt24BigEndian(this byte[] content, ref int offset)
        {
            Int24 value = content.ReadInt24BigEndian(ref offset);
            offset -= 3;
            return value;
        }

        /// <summary>
        /// Peek an Int24 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int24 PeekInt24LittleEndian(this byte[] content, ref int offset)
        {
            Int24 value = content.ReadInt24LittleEndian(ref offset);
            offset -= 3;
            return value;
        }

        /// <summary>
        /// Peek a UInt24 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt24 PeekUInt24(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekUInt24LittleEndian(ref offset);
            else
                return content.PeekUInt24BigEndian(ref offset);
        }

        /// <summary>
        /// Peek a UInt24 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt24 PeekUInt24BigEndian(this byte[] content, ref int offset)
        {
            UInt24 value = content.ReadUInt24BigEndian(ref offset);
            offset -= 3;
            return value;
        }

        /// <summary>
        /// Peek a UInt24 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt24 PeekUInt24LittleEndian(this byte[] content, ref int offset)
        {
            UInt24 value = content.ReadUInt24LittleEndian(ref offset);
            offset -= 3;
            return value;
        }

        /// <summary>
        /// Peek a Int32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt32 PeekInt32BothEndian(this byte[] content, ref int offset)
        {
            BothInt32 value = content.ReadInt32BothEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a UInt32 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 PeekUInt32BothEndian(this byte[] content, ref int offset)
        {
            BothUInt32 value = content.ReadUInt32BothEndian(ref offset);
            offset -= 8;
            return value;
        }

        /// <summary>
        /// Peek a DWORD (4-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 PeekDWORDBothEndian(this byte[] content, ref int offset)
            => content.PeekUInt32BothEndian(ref offset);

        /// <summary>
        /// Peek an Int48 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int48 PeekInt48(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekInt48LittleEndian(ref offset);
            else
                return content.PeekInt48BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an Int48 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int48 PeekInt48BigEndian(this byte[] content, ref int offset)
        {
            Int48 value = content.ReadInt48BigEndian(ref offset);
            offset -= 6;
            return value;
        }

        /// <summary>
        /// Peek an Int48 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int48 PeekInt48LittleEndian(this byte[] content, ref int offset)
        {
            Int48 value = content.ReadInt48LittleEndian(ref offset);
            offset -= 6;
            return value;
        }

        /// <summary>
        /// Peek a UInt48 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt48 PeekUInt48(this byte[] content, ref int offset)
        {
            if (BitConverter.IsLittleEndian)
                return content.PeekUInt48LittleEndian(ref offset);
            else
                return content.PeekUInt48BigEndian(ref offset);
        }

        /// <summary>
        /// Peek an UInt48 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt48 PeekUInt48BigEndian(this byte[] content, ref int offset)
        {
            UInt48 value = content.ReadUInt48BigEndian(ref offset);
            offset -= 6;
            return value;
        }

        /// <summary>
        /// Peek an UInt48 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt48 PeekUInt48LittleEndian(this byte[] content, ref int offset)
        {
            UInt48 value = content.ReadUInt48LittleEndian(ref offset);
            offset -= 6;
            return value;
        }

        /// <summary>
        /// Peek a Int64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt64 PeekInt64BothEndian(this byte[] content, ref int offset)
        {
            BothInt64 value = content.ReadInt64BothEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek a UInt64 without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 PeekUInt64BothEndian(this byte[] content, ref int offset)
        {
            BothUInt64 value = content.ReadUInt64BothEndian(ref offset);
            offset -= 16;
            return value;
        }

        /// <summary>
        /// Peek a QWORD (8-byte) without incrementing the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 PeekQWORDBothEndian(this byte[] content, ref int offset)
            => content.PeekUInt64BothEndian(ref offset);

        #endregion

        #region Try Read

        /// <summary>
        /// Read a UInt8 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadByteBothEndian(this byte[] content, ref int offset, out BothUInt8 value)
        {
            if (offset > content.Length - 2)
            {
                value = default(byte);
                return false;
            }

            value = content.ReadByteBothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Int8 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadSByteBothEndian(this byte[] content, ref int offset, out BothInt8 value)
        {
            if (offset > content.Length - 2)
            {
                value = default(sbyte);
                return false;
            }

            value = content.ReadSByteBothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Int16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt16BothEndian(this byte[] content, ref int offset, out BothInt16 value)
        {
            if (offset > content.Length - 4)
            {
                value = default(short);
                return false;
            }

            value = content.ReadInt16BothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt16 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt16BothEndian(this byte[] content, ref int offset, out BothUInt16 value)
        {
            if (offset > content.Length - 4)
            {
                value = default(ushort);
                return false;
            }

            value = content.ReadUInt16BothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a WORD (2-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadWORDBothEndian(this byte[] content, ref int offset, out BothUInt16 value)
            => content.TryReadUInt16BothEndian(ref offset, out value);

        /// <summary>
        /// Read an Int24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt24(this byte[] content, ref int offset, out Int24 value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadInt24LittleEndian(ref offset, out value);
            else
                return content.TryReadInt24BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read an Int24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt24BigEndian(this byte[] content, ref int offset, out Int24 value)
        {
            if (offset > content.Length - 3)
            {
                value = new Int24();
                return false;
            }

            value = content.ReadInt24BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt24LittleEndian(this byte[] content, ref int offset, out Int24 value)
        {
            if (offset > content.Length - 3)
            {
                value = new Int24();
                return false;
            }

            value = content.ReadInt24LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt24(this byte[] content, ref int offset, out UInt24 value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadUInt24LittleEndian(ref offset, out value);
            else
                return content.TryReadUInt24BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a UInt24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt24BigEndian(this byte[] content, ref int offset, out UInt24 value)
        {
            if (offset > content.Length - 3)
            {
                value = new UInt24();
                return false;
            }

            value = content.ReadUInt24BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt24 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt24LittleEndian(this byte[] content, ref int offset, out UInt24 value)
        {
            if (offset > content.Length - 3)
            {
                value = new UInt24();
                return false;
            }

            value = content.ReadUInt24LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Int32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt32BothEndian(this byte[] content, ref int offset, out BothInt32 value)
        {
            if (offset > content.Length - 8)
            {
                value = default(int);
                return false;
            }

            value = content.ReadInt32BothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt32 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt32BothEndian(this byte[] content, ref int offset, out BothUInt32 value)
        {
            if (offset > content.Length - 8)
            {
                value = default(uint);
                return false;
            }

            value = content.ReadUInt32BothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a DWORD (4-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadDWORDBothEndian(this byte[] content, ref int offset, out BothUInt32 value)
            => content.TryReadUInt32BothEndian(ref offset, out value);

        /// <summary>
        /// Read an Int48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt48(this byte[] content, ref int offset, out Int48 value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadInt48LittleEndian(ref offset, out value);
            else
                return content.TryReadInt48BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read an Int48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt48BigEndian(this byte[] content, ref int offset, out Int48 value)
        {
            if (offset > content.Length - 6)
            {
                value = new Int48();
                return false;
            }

            value = content.ReadInt48BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an Int48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt48LittleEndian(this byte[] content, ref int offset, out Int48 value)
        {
            if (offset > content.Length - 6)
            {
                value = new Int48();
                return false;
            }

            value = content.ReadInt48LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt48(this byte[] content, ref int offset, out UInt48 value)
        {
            if (BitConverter.IsLittleEndian)
                return content.TryReadUInt48LittleEndian(ref offset, out value);
            else
                return content.TryReadUInt48BigEndian(ref offset, out value);
        }

        /// <summary>
        /// Read a UInt48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt48BigEndian(this byte[] content, ref int offset, out UInt48 value)
        {
            if (offset > content.Length - 6)
            {
                value = new UInt48();
                return false;
            }

            value = content.ReadUInt48BigEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read an UInt48 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt48LittleEndian(this byte[] content, ref int offset, out UInt48 value)
        {
            if (offset > content.Length - 6)
            {
                value = new UInt48();
                return false;
            }

            value = content.ReadUInt48LittleEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a Int64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt64BothEndian(this byte[] content, ref int offset, out BothInt64 value)
        {
            if (offset > content.Length - 16)
            {
                value = default(long);
                return false;
            }

            value = content.ReadInt64BothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a UInt64 and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt64BothEndian(this byte[] content, ref int offset, out BothUInt64 value)
        {
            if (offset > content.Length - 16)
            {
                value = default(ulong);
                return false;
            }

            value = content.ReadUInt64BothEndian(ref offset);
            return true;
        }

        /// <summary>
        /// Read a QWORD (8-byte) and increment the pointer to an array
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadQWORDBothEndian(this byte[] content, ref int offset, out BothUInt64 value)
            => content.TryReadUInt64BothEndian(ref offset, out value);

        #endregion
    }
}
