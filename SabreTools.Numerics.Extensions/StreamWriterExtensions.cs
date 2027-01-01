using System;
using System.IO;
using SabreTools.IO.Extensions;

namespace SabreTools.Numerics.Extensions
{
    /// <summary>
    /// Extensions for Streams
    /// </summary>
    public static class StreamWriterExtensions
    {
        /// <summary>
        /// Write a UInt8
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothUInt8 value)
        {
            bool actual = stream.Write(value.LittleEndian);
            actual &= stream.Write(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write a Int8
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothInt8 value)
        {
            bool actual = stream.Write(value.LittleEndian);
            actual &= stream.Write(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write a Int16
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothInt16 value)
        {
            bool actual = stream.WriteLittleEndian(value.LittleEndian);
            actual &= stream.WriteBigEndian(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write a UInt16
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothUInt16 value)
        {
            bool actual = stream.WriteLittleEndian(value.LittleEndian);
            actual &= stream.WriteBigEndian(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write an Int24
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this Stream stream, Int24 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.WriteLittleEndian(value);
            else
                return stream.WriteBigEndian(value);
        }

        /// <summary>
        /// Write an Int24
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this Stream stream, Int24 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write an Int24
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this Stream stream, Int24 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write a UInt24
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this Stream stream, UInt24 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.WriteLittleEndian(value);
            else
                return stream.WriteBigEndian(value);
        }

        /// <summary>
        /// Write a UInt24
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this Stream stream, UInt24 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write a UInt24
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this Stream stream, UInt24 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write a Int32
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothInt32 value)
        {
            bool actual = stream.WriteLittleEndian(value.LittleEndian);
            actual &= stream.WriteBigEndian(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write a UInt32
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothUInt32 value)
        {
            bool actual = stream.WriteLittleEndian(value.LittleEndian);
            actual &= stream.WriteBigEndian(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write an Int48
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this Stream stream, Int48 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.WriteLittleEndian(value);
            else
                return stream.WriteBigEndian(value);
        }

        /// <summary>
        /// Write an Int48
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this Stream stream, Int48 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write an Int48
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this Stream stream, Int48 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write a UInt48
        /// </summary>
        /// <remarks>Writes in machine native format</remarks>
        public static bool Write(this Stream stream, UInt48 value)
        {
            if (BitConverter.IsLittleEndian)
                return stream.WriteLittleEndian(value);
            else
                return stream.WriteBigEndian(value);
        }

        /// <summary>
        /// Write a UInt48
        /// </summary>
        /// <remarks>Writes in big-endian format</remarks>
        public static bool WriteBigEndian(this Stream stream, UInt48 value)
        {
            byte[] buffer = value.GetBytesBigEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write a UInt48
        /// </summary>
        /// <remarks>Writes in little-endian format</remarks>
        public static bool WriteLittleEndian(this Stream stream, UInt48 value)
        {
            byte[] buffer = value.GetBytesLittleEndian();
            return WriteFromBuffer(stream, buffer);
        }

        /// <summary>
        /// Write a Int64
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothInt64 value)
        {
            bool actual = stream.WriteLittleEndian(value.LittleEndian);
            actual &= stream.WriteBigEndian(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write a UInt64
        /// </summary>
        /// <remarks>Writes in both-endian format</remarks>
        public static bool WriteBothEndian(this Stream stream, BothUInt64 value)
        {
            bool actual = stream.WriteLittleEndian(value.LittleEndian);
            actual &= stream.WriteBigEndian(value.BigEndian);
            return actual;
        }

        /// <summary>
        /// Write an array of bytes to the stream
        /// </summary>
        private static bool WriteFromBuffer(Stream stream, byte[] value)
        {
            // If the stream is not writable
            if (!stream.CanWrite)
                return false;

            // Handle the 0-byte case
            if (value.Length == 0)
                return true;

            // Handle the general case, forcing a write of the correct length
            stream.Write(value, 0, value.Length);
            return true;
        }
    }
}
