using System;
using System.IO;
using SabreTools.IO.Extensions;

namespace SabreTools.Numerics.Extensions
{
    /// <summary>
    /// Extensions for BinaryReader
    /// </summary>
    public static class BinaryReaderExtensions
    {
        #region Exact Read

        /// <inheritdoc cref="BinaryReader.ReadByte"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt8 ReadByteBothEndian(this BinaryReader reader)
        {
            byte le = reader.ReadByte();
            byte be = reader.ReadByte();
            return new BothUInt8(le, be);
        }

        /// <inheritdoc cref="BinaryReader.ReadSByte"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt8 ReadSByteBothEndian(this BinaryReader reader)
        {
            sbyte le = reader.ReadSByte();
            sbyte be = reader.ReadSByte();
            return new BothInt8(le, be);
        }

        /// <inheritdoc cref="BinaryReader.ReadInt16"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt16 ReadInt16BothEndian(this BinaryReader reader)
        {
            short le = reader.ReadInt16LittleEndian();
            short be = reader.ReadInt16BigEndian();
            return new BothInt16(le, be);
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt16"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 ReadUInt16BothEndian(this BinaryReader reader)
        {
            ushort le = reader.ReadUInt16LittleEndian();
            ushort be = reader.ReadUInt16BigEndian();
            return new BothUInt16(le, be);
        }

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt16 ReadWORDBothEndian(this BinaryReader reader)
            => reader.ReadUInt16BothEndian();

        /// <summary>
        /// Read an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int24 ReadInt24(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadInt24LittleEndian();
            else
                return reader.ReadInt24BigEndian();
        }

        /// <summary>
        /// Read an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int24 ReadInt24BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(3);
            return buffer.ToInt24BigEndian();
        }

        /// <summary>
        /// Read an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int24 ReadInt24LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(3);
            return buffer.ToInt24LittleEndian();
        }

        /// <summary>
        /// Read a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt24 ReadUInt24(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadUInt24LittleEndian();
            else
                return reader.ReadUInt24BigEndian();
        }

        /// <summary>
        /// Read a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt24 ReadUInt24BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(3);
            return buffer.ToUInt24BigEndian();
        }

        /// <summary>
        /// Read a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt24 ReadUInt24LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(3);
            return buffer.ToUInt24LittleEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadInt32"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt32 ReadInt32BothEndian(this BinaryReader reader)
        {
            int le = reader.ReadInt32LittleEndian();
            int be = reader.ReadInt32BigEndian();
            return new BothInt32(le, be);
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt32"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 ReadUInt32BothEndian(this BinaryReader reader)
        {
            uint le = reader.ReadUInt32LittleEndian();
            uint be = reader.ReadUInt32BigEndian();
            return new BothUInt32(le, be);
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt32 ReadDWORDBothEndian(this BinaryReader reader)
            => reader.ReadUInt32BothEndian();

        /// <summary>
        /// Read an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static Int48 ReadInt48(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadInt48LittleEndian();
            else
                return reader.ReadInt48BigEndian();
        }

        /// <summary>
        /// Read an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int48 ReadInt48BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(6);
            return buffer.ToInt48BigEndian();
        }

        /// <summary>
        /// Read an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int48 ReadInt48LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(6);
            return buffer.ToInt48LittleEndian();
        }

        /// <summary>
        /// Read a UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static UInt48 ReadUInt48(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.ReadUInt48LittleEndian();
            else
                return reader.ReadUInt48BigEndian();
        }

        /// <summary>
        /// Read a UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt48 ReadUInt48BigEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(6);
            return buffer.ToUInt48BigEndian();
        }

        /// <summary>
        /// Read an UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt48 ReadUInt48LittleEndian(this BinaryReader reader)
        {
            byte[] buffer = reader.ReadBytes(6);
            return buffer.ToUInt48LittleEndian();
        }

        /// <inheritdoc cref="BinaryReader.ReadInt64"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothInt64 ReadInt64BothEndian(this BinaryReader reader)
        {
            long le = reader.ReadInt64LittleEndian();
            long be = reader.ReadInt64BigEndian();
            return new BothInt64(le, be);
        }

        /// <inheritdoc cref="BinaryReader.ReadUInt64"/>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 ReadUInt64BothEndian(this BinaryReader reader)
        {
            ulong le = reader.ReadUInt64LittleEndian();
            ulong be = reader.ReadUInt64BigEndian();
            return new BothUInt64(le, be);
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static BothUInt64 ReadQWORDBothEndian(this BinaryReader reader)
            => reader.ReadUInt64BothEndian();

        #endregion

        #region Peek Read

        /// <summary>
        /// Peek a UInt8 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt8 PeekByteBothEndian(this BinaryReader reader)
        {
            BothUInt8 value = reader.ReadByteBothEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int8 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt8 PeekSByteBothEndian(this BinaryReader reader)
        {
            BothInt8 value = reader.ReadSByteBothEndian();
            reader.BaseStream.Seek(-2, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt16 PeekInt16BothEndian(this BinaryReader reader)
        {
            BothInt16 value = reader.ReadInt16BothEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt16 PeekUInt16BothEndian(this BinaryReader reader)
        {
            BothUInt16 value = reader.ReadUInt16BothEndian();
            reader.BaseStream.Seek(-4, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt16 PeekWORDBothEndian(this BinaryReader reader)
            => reader.PeekUInt16BothEndian();

        /// <summary>
        /// Peek an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int24 PeekInt24(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekInt24LittleEndian();
            else
                return reader.PeekInt24BigEndian();
        }

        /// <summary>
        /// Peek an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int24 PeekInt24BigEndian(this BinaryReader reader)
        {
            Int24 value = reader.ReadInt24BigEndian();
            reader.BaseStream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int24 PeekInt24LittleEndian(this BinaryReader reader)
        {
            Int24 value = reader.ReadInt24LittleEndian();
            reader.BaseStream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt24 PeekUInt24(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekUInt24LittleEndian();
            else
                return reader.PeekUInt24BigEndian();
        }

        /// <summary>
        /// Peek a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt24 PeekUInt24BigEndian(this BinaryReader reader)
        {
            UInt24 value = reader.ReadUInt24BigEndian();
            reader.BaseStream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt24 PeekUInt24LittleEndian(this BinaryReader reader)
        {
            UInt24 value = reader.ReadUInt24LittleEndian();
            reader.BaseStream.Seek(-3, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt32 PeekInt32BothEndian(this BinaryReader reader)
        {
            BothInt32 value = reader.ReadInt32BothEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt32 PeekUInt32BothEndian(this BinaryReader reader)
        {
            BothUInt32 value = reader.ReadUInt32BothEndian();
            reader.BaseStream.Seek(-8, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt32 PeekDWORDBothEndian(this BinaryReader reader)
            => reader.PeekUInt32BothEndian();

        /// <summary>
        /// Peek an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int48 PeekInt48(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekInt48LittleEndian();
            else
                return reader.PeekInt48BigEndian();
        }

        /// <summary>
        /// Peek an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int48 PeekInt48BigEndian(this BinaryReader reader)
        {
            Int48 value = reader.ReadInt48BigEndian();
            reader.BaseStream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static Int48 PeekInt48LittleEndian(this BinaryReader reader)
        {
            Int48 value = reader.ReadInt48LittleEndian();
            reader.BaseStream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt48 PeekUInt48(this BinaryReader reader)
        {
            if (BitConverter.IsLittleEndian)
                return reader.PeekUInt48LittleEndian();
            else
                return reader.PeekUInt48BigEndian();
        }

        /// <summary>
        /// Peek an UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt48 PeekUInt48BigEndian(this BinaryReader reader)
        {
            UInt48 value = reader.ReadUInt48BigEndian();
            reader.BaseStream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek an UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static UInt48 PeekUInt48LittleEndian(this BinaryReader reader)
        {
            UInt48 value = reader.ReadUInt48LittleEndian();
            reader.BaseStream.Seek(-6, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothInt64 PeekInt64BothEndian(this BinaryReader reader)
        {
            BothInt64 value = reader.ReadInt64BothEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt64 PeekUInt64BothEndian(this BinaryReader reader)
        {
            BothUInt64 value = reader.ReadUInt64BothEndian();
            reader.BaseStream.Seek(-16, SeekOrigin.Current);
            return value;
        }

        /// <summary>
        /// Peek a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        /// <remarks>Only works properly on seekable streams</remarks>
        public static BothUInt64 PeekQWORDBothEndian(this BinaryReader reader)
            => reader.PeekUInt64BothEndian();

        #endregion

        #region Try Read

        /// <summary>
        /// Read a UInt8 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadByteBothEndian(this BinaryReader reader, out BothUInt8 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default(byte);
                return false;
            }

            value = reader.ReadByteBothEndian();
            return true;
        }

        /// <summary>
        /// Read a Int8 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadSByteBothEndian(this BinaryReader reader, out BothInt8 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 2)
            {
                value = default(sbyte);
                return false;
            }

            value = reader.ReadSByteBothEndian();
            return true;
        }

        /// <summary>
        /// Read a Int16 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt16BothEndian(this BinaryReader reader, out BothInt16 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default(short);
                return false;
            }

            value = reader.ReadInt16BothEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt16 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt16BothEndian(this BinaryReader reader, out BothUInt16 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 4)
            {
                value = default(ushort);
                return false;
            }

            value = reader.ReadUInt16BothEndian();
            return true;
        }

        /// <summary>
        /// Read a WORD (2-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadWORDBothEndian(this BinaryReader reader, out BothUInt16 value)
            => reader.TryReadUInt16BothEndian(out value);

        /// <summary>
        /// Read an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt24(this BinaryReader reader, out Int24 value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadInt24LittleEndian(out value);
            else
                return reader.TryReadInt24BigEndian(out value);
        }

        /// <summary>
        /// Read an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt24BigEndian(this BinaryReader reader, out Int24 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 3)
            {
                value = new Int24();
                return false;
            }

            value = reader.ReadInt24BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int24 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt24LittleEndian(this BinaryReader reader, out Int24 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 3)
            {
                value = new Int24();
                return false;
            }

            value = reader.ReadInt24LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt24(this BinaryReader reader, out UInt24 value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadUInt24LittleEndian(out value);
            else
                return reader.TryReadUInt24BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt24BigEndian(this BinaryReader reader, out UInt24 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 3)
            {
                value = new UInt24();
                return false;
            }

            value = reader.ReadUInt24BigEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt24 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt24LittleEndian(this BinaryReader reader, out UInt24 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 3)
            {
                value = new UInt24();
                return false;
            }

            value = reader.ReadUInt24LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a Int32 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt32BothEndian(this BinaryReader reader, out BothInt32 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default(int);
                return false;
            }

            value = reader.ReadInt32BothEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt32 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt32BothEndian(this BinaryReader reader, out BothUInt32 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 8)
            {
                value = default(uint);
                return false;
            }

            value = reader.ReadUInt32BothEndian();
            return true;
        }

        /// <summary>
        /// Read a DWORD (4-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadDWORDBothEndian(this BinaryReader reader, out BothUInt32 value)
            => reader.TryReadUInt32BothEndian(out value);

        /// <summary>
        /// Read an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadInt48(this BinaryReader reader, out Int48 value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadInt48LittleEndian(out value);
            else
                return reader.TryReadInt48BigEndian(out value);
        }

        /// <summary>
        /// Read an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadInt48BigEndian(this BinaryReader reader, out Int48 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 6)
            {
                value = new Int48();
                return false;
            }

            value = reader.ReadInt48BigEndian();
            return true;
        }

        /// <summary>
        /// Read an Int48 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadInt48LittleEndian(this BinaryReader reader, out Int48 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 6)
            {
                value = new Int48();
                return false;
            }

            value = reader.ReadInt48LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in machine native format</remarks>
        public static bool TryReadUInt48(this BinaryReader reader, out UInt48 value)
        {
            if (BitConverter.IsLittleEndian)
                return reader.TryReadUInt48LittleEndian(out value);
            else
                return reader.TryReadUInt48BigEndian(out value);
        }

        /// <summary>
        /// Read a UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static bool TryReadUInt48BigEndian(this BinaryReader reader, out UInt48 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 6)
            {
                value = new UInt48();
                return false;
            }

            value = reader.ReadUInt48BigEndian();
            return true;
        }

        /// <summary>
        /// Read an UInt48 from the base stream
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static bool TryReadUInt48LittleEndian(this BinaryReader reader, out UInt48 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 6)
            {
                value = new UInt48();
                return false;
            }

            value = reader.ReadUInt48LittleEndian();
            return true;
        }

        /// <summary>
        /// Read a Int64 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadInt64BothEndian(this BinaryReader reader, out BothInt64 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default(long);
                return false;
            }

            value = reader.ReadInt64BothEndian();
            return true;
        }

        /// <summary>
        /// Read a UInt64 from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadUInt64BothEndian(this BinaryReader reader, out BothUInt64 value)
        {
            if (reader.BaseStream.Position > reader.BaseStream.Length - 16)
            {
                value = default(ulong);
                return false;
            }

            value = reader.ReadUInt64BothEndian();
            return true;
        }

        /// <summary>
        /// Read a QWORD (8-byte) from the base stream
        /// </summary>
        /// <remarks>Reads in both-endian format</remarks>
        public static bool TryReadQWORDBothEndian(this BinaryReader reader, out BothUInt64 value)
            => reader.TryReadUInt64BothEndian(out value);

        #endregion
    }
}
