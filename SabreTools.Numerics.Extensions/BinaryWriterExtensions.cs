using System;
using System.IO;
using SabreTools.IO.Extensions;

namespace SabreTools.Numerics.Extensions
{
    /// <summary>
    /// Extensions for BinaryWriter
    /// </summary>
    public static class BinaryWriterExtensions
    {
        /// <inheritdoc cref="BinaryWriter.Write(byte)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothUInt8 value)
        {
            writer.Write(value.LittleEndian);
            writer.Write(value.BigEndian);
            return true;
        }

        /// <inheritdoc cref="BinaryWriter.Write(sbyte)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothInt8 value)
        {
            writer.Write(value.LittleEndian);
            writer.Write(value.BigEndian);
            return true;
        }

        /// <inheritdoc cref="BinaryWriter.Write(short)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothInt16 value)
        {
            writer.WriteLittleEndian(value.LittleEndian);
            writer.WriteBigEndian(value.BigEndian);
            return true;
        }

        /// <inheritdoc cref="BinaryWriter.Write(ushort)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothUInt16 value)
        {
            writer.WriteLittleEndian(value.LittleEndian);
            writer.WriteBigEndian(value.BigEndian);
            return true;
        }

        /// <summary>
        /// Write an Int24 to the underlying stream
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this BinaryWriter writer, Int24 value)
        {
            if (BitConverter.IsLittleEndian)
                return writer.WriteLittleEndian(value);
            else
                return writer.WriteBigEndian(value);
        }

        /// <summary>
        /// Write an Int24 to the underlying stream
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this BinaryWriter writer, Int24 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <summary>
        /// Write an Int24 to the underlying stream
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this BinaryWriter writer, Int24 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <summary>
        /// Write a UInt24 to the underlying stream
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this BinaryWriter writer, UInt24 value)
        {
            if (BitConverter.IsLittleEndian)
                return writer.WriteLittleEndian(value);
            else
                return writer.WriteBigEndian(value);
        }

        /// <summary>
        /// Write a UInt24 to the underlying stream
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this BinaryWriter writer, UInt24 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <summary>
        /// Write a UInt24 to the underlying stream
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this BinaryWriter writer, UInt24 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <inheritdoc cref="BinaryWriter.Write(int)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothInt32 value)
        {
            writer.WriteLittleEndian(value.LittleEndian);
            writer.WriteBigEndian(value.BigEndian);
            return true;
        }

        /// <inheritdoc cref="BinaryWriter.Write(uint)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothUInt32 value)
        {
            writer.WriteLittleEndian(value.LittleEndian);
            writer.WriteBigEndian(value.BigEndian);
            return true;
        }

        /// <summary>
        /// Write an Int48 to the underlying stream
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this BinaryWriter writer, Int48 value)
        {
            if (BitConverter.IsLittleEndian)
                return writer.WriteLittleEndian(value);
            else
                return writer.WriteBigEndian(value);
        }

        /// <summary>
        /// Write an Int48 to the underlying stream
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this BinaryWriter writer, Int48 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <summary>
        /// Write an Int48 to the underlying stream
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this BinaryWriter writer, Int48 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <summary>
        /// Write a UInt48 to the underlying stream
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this BinaryWriter writer, UInt48 value)
        {
            if (BitConverter.IsLittleEndian)
                return writer.WriteLittleEndian(value);
            else
                return writer.WriteBigEndian(value);
        }

        /// <summary>
        /// Write a UInt48 to the underlying stream
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this BinaryWriter writer, UInt48 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <summary>
        /// Write a UInt48 to the underlying stream
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this BinaryWriter writer, UInt48 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(writer, buffer);
        }

        /// <inheritdoc cref="BinaryWriter.Write(long)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothInt64 value)
        {
            writer.WriteLittleEndian(value.LittleEndian);
            writer.WriteBigEndian(value.BigEndian);
            return true;
        }

        /// <inheritdoc cref="BinaryWriter.Write(ulong)"/>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this BinaryWriter writer, BothUInt64 value)
        {
            writer.WriteLittleEndian(value.LittleEndian);
            writer.WriteBigEndian(value.BigEndian);
            return true;
        }

        /// <summary>
        /// Write an array of bytes to the underlying stream
        /// </summary>
        private static bool WriteFromBuffer(BinaryWriter writer, byte[] value)
        {
            // If the stream is not writable
            if (!writer.BaseStream.CanWrite)
                return false;

            // Handle the 0-byte case
            if (value.Length == 0)
                return true;

            // Handle the general case, forcing a write of the correct length
            writer.Write(value, 0, value.Length);
            return true;
        }
    }
}
