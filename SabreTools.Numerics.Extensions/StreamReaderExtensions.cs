using System;
using System.IO;
using SabreTools.IO.Extensions;

namespace SabreTools.Numerics.Extensions
{
    /// <summary>
    /// Extensions for Streams
    /// </summary>
    public static class StreamReaderExtensions
    {
        #region Exact Read

        /// <summary>
        /// Read a UInt8 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt8 ReadByteBothEndian(this Stream stream)
        {
            byte le = stream.ReadByteValue();
            byte be = stream.ReadByteValue();
            return new BothUInt8(le, be);
        }

        /// <summary>
        /// Read a UInt8 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt8 ReadSByteBothEndian(this Stream stream)
        {
            sbyte le = stream.ReadSByte();
            sbyte be = stream.ReadSByte();
            return new BothInt8(le, be);
        }

        /// <summary>
        /// Read a Int16 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt16 ReadInt16BothEndian(this Stream stream)
        {
            short le = stream.ReadInt16LittleEndian();
            short be = stream.ReadInt16BigEndian();
            return new BothInt16(le, be);
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 ReadUInt16BothEndian(this Stream stream)
        {
            ushort le = stream.ReadUInt16LittleEndian();
            ushort be = stream.ReadUInt16BigEndian();
            return new BothUInt16(le, be);
        }

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 ReadWORDBothEndian(this Stream stream)
            => stream.ReadUInt16BothEndian();

        /// <summary>
        /// Read an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int24 ReadInt24(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadInt24LittleEndian();
            else
                return stream.ReadInt24BigEndian();
        }

        /// <summary>
        /// Read an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int24 ReadInt24BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 3);
            return buffer.ToInt24BigEndian();
        }

        /// <summary>
        /// Read an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int24 ReadInt24LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 3);
            return buffer.ToInt24LittleEndian();
        }

        /// <summary>
        /// Read a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt24 ReadUInt24(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadUInt24LittleEndian();
            else
                return stream.ReadUInt24BigEndian();
        }

        /// <summary>
        /// Read a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt24 ReadUInt24BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 3);
            return buffer.ToUInt24BigEndian();
        }

        /// <summary>
        /// Read a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt24 ReadUInt24LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 3);
            return buffer.ToUInt24LittleEndian();
        }

        /// <summary>
        /// Read a Int32 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt32 ReadInt32BothEndian(this Stream stream)
        {
            int le = stream.ReadInt32LittleEndian();
            int be = stream.ReadInt32BigEndian();
            return new BothInt32(le, be);
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 ReadUInt32BothEndian(this Stream stream)
        {
            uint le = stream.ReadUInt32LittleEndian();
            uint be = stream.ReadUInt32BigEndian();
            return new BothUInt32(le, be);
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 ReadDWORDBothEndian(this Stream stream)
            => stream.ReadUInt32BothEndian();

        /// <summary>
        /// Read an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int48 ReadInt48(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadInt48LittleEndian();
            else
                return stream.ReadInt48BigEndian();
        }

        /// <summary>
        /// Read an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int48 ReadInt48BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 6);
            return buffer.ToInt48BigEndian();
        }

        /// <summary>
        /// Read an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int48 ReadInt48LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 6);
            return buffer.ToInt48LittleEndian();
        }

        /// <summary>
        /// Read a UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt48 ReadUInt48(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.ReadUInt48LittleEndian();
            else
                return stream.ReadUInt48BigEndian();
        }

        /// <summary>
        /// Read a UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt48 ReadUInt48BigEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 6);
            return buffer.ToUInt48BigEndian();
        }

        /// <summary>
        /// Read an UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt48 ReadUInt48LittleEndian(this Stream stream)
        {
            byte[] buffer = ReadExactlyToBuffer(stream, 6);
            return buffer.ToUInt48LittleEndian();
        }

        /// <summary>
        /// Read a Int64 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt64 ReadInt64BothEndian(this Stream stream)
        {
            long le = stream.ReadInt64LittleEndian();
            long be = stream.ReadInt64BigEndian();
            return new BothInt64(le, be);
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 ReadUInt64BothEndian(this Stream stream)
        {
            ulong le = stream.ReadUInt64LittleEndian();
            ulong be = stream.ReadUInt64BigEndian();
            return new BothUInt64(le, be);
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 ReadQWORDBothEndian(this Stream stream)
            => stream.ReadUInt64BothEndian();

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

        #region Peek Read

        /// <summary>
        /// Peek a UInt8 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt8 PeekByteBothEndian(this Stream stream)
        {
            BothUInt8 value = stream.ReadByteBothEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int8 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt8 PeekSByteBothEndian(this Stream stream)
        {
            BothInt8 value = stream.ReadSByteBothEndian();
            stream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int16 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt16 PeekInt16BothEndian(this Stream stream)
        {
            BothInt16 value = stream.ReadInt16BothEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt16 PeekUInt16BothEndian(this Stream stream)
        {
            BothUInt16 value = stream.ReadUInt16BothEndian();
            stream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt16 PeekWORDBothEndian(this Stream stream)
            => stream.PeekUInt16BothEndian();

        /// <summary>
        /// Peek an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int24 PeekInt24(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekInt24LittleEndian();
            else
                return stream.PeekInt24BigEndian();
        }

        /// <summary>
        /// Peek an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int24 PeekInt24BigEndian(this Stream stream)
        {
            Int24 value = stream.ReadInt24BigEndian();
            stream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int24 PeekInt24LittleEndian(this Stream stream)
        {
            Int24 value = stream.ReadInt24LittleEndian();
            stream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt24 PeekUInt24(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekUInt24LittleEndian();
            else
                return stream.PeekUInt24BigEndian();
        }

        /// <summary>
        /// Peek a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt24 PeekUInt24BigEndian(this Stream stream)
        {
            UInt24 value = stream.ReadUInt24BigEndian();
            stream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt24 PeekUInt24LittleEndian(this Stream stream)
        {
            UInt24 value = stream.ReadUInt24LittleEndian();
            stream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int32 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt32 PeekInt32BothEndian(this Stream stream)
        {
            BothInt32 value = stream.ReadInt32BothEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt32 PeekUInt32BothEndian(this Stream stream)
        {
            BothUInt32 value = stream.ReadUInt32BothEndian();
            stream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt32 PeekDWORDBothEndian(this Stream stream)
            => stream.PeekUInt32BothEndian();

        /// <summary>
        /// Peek an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int48 PeekInt48(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekInt48LittleEndian();
            else
                return stream.PeekInt48BigEndian();
        }

        /// <summary>
        /// Peek an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int48 PeekInt48BigEndian(this Stream stream)
        {
            Int48 value = stream.ReadInt48BigEndian();
            stream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int48 PeekInt48LittleEndian(this Stream stream)
        {
            Int48 value = stream.ReadInt48LittleEndian();
            stream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt48 PeekUInt48(this Stream stream)
        {
            if (BitConverter.IsLittleEndian)
                return stream.PeekUInt48LittleEndian();
            else
                return stream.PeekUInt48BigEndian();
        }

        /// <summary>
        /// Peek an UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt48 PeekUInt48BigEndian(this Stream stream)
        {
            UInt48 value = stream.ReadUInt48BigEndian();
            stream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt48 PeekUInt48LittleEndian(this Stream stream)
        {
            UInt48 value = stream.ReadUInt48LittleEndian();
            stream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int64 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt64 PeekInt64BothEndian(this Stream stream)
        {
            BothInt64 value = stream.ReadInt64BothEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt64 PeekUInt64BothEndian(this Stream stream)
        {
            BothUInt64 value = stream.ReadUInt64BothEndian();
            stream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt64 PeekQWORDBothEndian(this Stream stream)
            => stream.PeekUInt64BothEndian();

        #endregion

        #region Try Read

        /// <summary>
        /// Read a UInt8 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadByteBothEndian(this Stream stream, out BothUInt8 value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default(byte);
                return false;
            }

            value = stream.ReadByteBothEndian();
            return true;
        }

        /// <summary>
        /// Read a Int8 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadSByteBothEndian(this Stream stream, out BothInt8 value)
        {
            if (stream.Position > stream.Length - 2)
            {
                value = default(sbyte);
                return false;
            }

            value = stream.ReadSByteBothEndian();
            return true;
        }

        /// <summary>
        /// Read a Int16 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt16BothEndian(this Stream stream, out BothInt16 value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default(short);
                return false;
            }

            value = stream.ReadInt16BothEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt16 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt16BothEndian(this Stream stream, out BothUInt16 value)
        {
            if (stream.Position > stream.Length - 4)
            {
                value = default(ushort);
                return false;
            }

            value = stream.ReadUInt16BothEndian();
            return true;
        }

        /// <summary>
        /// Read a WORD (2-byte) from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadWORDBothEndian(this Stream stream, out BothUInt16 value)
            => stream.TryReadUInt16BothEndian(out value);

        /// <summary>
        /// Read an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt24(this Stream stream, out Int24 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadInt24LittleEndian(out value);
            else
                return stream.TryReadInt24BigEndian(out value);
        }

        /// <summary>
        /// Read an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt24BigEndian(this Stream stream, out Int24 value)
        {
            if (stream.Position > stream.Length - 3)
            {
                value = new Int24();
                return false;
            }

            value = stream.ReadInt24BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int24 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt24LittleEndian(this Stream stream, out Int24 value)
        {
            if (stream.Position > stream.Length - 3)
            {
                value = new Int24();
                return false;
            }

            value = stream.ReadInt24LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt24(this Stream stream, out UInt24 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadUInt24LittleEndian(out value);
            else
                return stream.TryReadUInt24BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt24BigEndian(this Stream stream, out UInt24 value)
        {
            if (stream.Position > stream.Length - 3)
            {
                value = new UInt24();
                return false;
            }

            value = stream.ReadUInt24BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt24 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt24LittleEndian(this Stream stream, out UInt24 value)
        {
            if (stream.Position > stream.Length - 3)
            {
                value = new UInt24();
                return false;
            }

            value = stream.ReadUInt24LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a Int32 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt32BothEndian(this Stream stream, out BothInt32 value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default(int);
                return false;
            }

            value = stream.ReadInt32BothEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt32 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt32BothEndian(this Stream stream, out BothUInt32 value)
        {
            if (stream.Position > stream.Length - 8)
            {
                value = default(uint);
                return false;
            }

            value = stream.ReadUInt32BothEndian();
            return true;
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadDWORDBothEndian(this Stream stream, out BothUInt32 value)
            => stream.TryReadUInt32BothEndian(out value);

        /// <summary>
        /// Read an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt48(this Stream stream, out Int48 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadInt48LittleEndian(out value);
            else
                return stream.TryReadInt48BigEndian(out value);
        }

        /// <summary>
        /// Read an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt48BigEndian(this Stream stream, out Int48 value)
        {
            if (stream.Position > stream.Length - 6)
            {
                value = new Int48();
                return false;
            }

            value = stream.ReadInt48BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int48 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt48LittleEndian(this Stream stream, out Int48 value)
        {
            if (stream.Position > stream.Length - 6)
            {
                value = new Int48();
                return false;
            }

            value = stream.ReadInt48LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt48(this Stream stream, out UInt48 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.TryReadUInt48LittleEndian(out value);
            else
                return stream.TryReadUInt48BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt48BigEndian(this Stream stream, out UInt48 value)
        {
            if (stream.Position > stream.Length - 6)
            {
                value = new UInt48();
                return false;
            }

            value = stream.ReadUInt48BigEndian();
            return true;
        }

        /// <summary>
        /// Read an UInt48 from the stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt48LittleEndian(this Stream stream, out UInt48 value)
        {
            if (stream.Position > stream.Length - 6)
            {
                value = new UInt48();
                return false;
            }

            value = stream.ReadUInt48LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a Int64 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt64BothEndian(this Stream stream, out BothInt64 value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default(long);
                return false;
            }

            value = stream.ReadInt64BothEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt64 from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt64BothEndian(this Stream stream, out BothUInt64 value)
        {
            if (stream.Position > stream.Length - 16)
            {
                value = default(ulong);
                return false;
            }

            value = stream.ReadUInt64BothEndian();
            return true;
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadQWORDBothEndian(this Stream stream, out BothUInt64 value)
            => stream.TryReadUInt64BothEndian(out value);

        #endregion
    }
}
