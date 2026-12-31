using System;
using System.IO;
using Nanook.GrindCore;
using Nanook.GrindCore.DeflateZLib;
using SabreTools.Numerics.Extensions;

namespace SabreTools.IO.Compression.MSZIP
{
    /// <see href="https://officeprotocoldoc.z19.web.core.windows.net/files/MS-MCI/%5bMS-MCI%5d.pdf"/>
    public class Decompressor
    {
        /// <summary>
        /// 32KiB of history, followed by the current uncompressed block
        /// </summary>
        /// <remarks>The last byte is only used if a block is larger than 32KiB</remarks>
        private readonly byte[] _buffer = new byte[(2 * _blockSize) + 1];

        /// <summary>
        /// Header of an uncompressed DEFLATE block of 32KiB that is not the last one
        /// </summary>
        private static readonly byte[] _storedHeader = [0x00, 0x00, 0x80, 0xFF, 0x7F];

        /// <summary>
        /// Input for zlib, reused for all blocks
        /// </summary>
        private readonly MemoryStream _input = new();

        /// <summary>
        /// Indicates if the native zlib library can be used
        /// </summary>
        private bool _useZlib = true;

        /// <summary>
        /// Maximum size of an uncompressed block (32KiB)
        /// </summary>
        private const int _blockSize = 0x8000;

        #region Constructors

        /// <summary>
        /// Create a MS-ZIP decompressor
        /// </summary>
        private Decompressor() { }

        /// <summary>
        /// Create a MS-ZIP decompressor
        /// </summary>
        public static Decompressor Create() => new();

        #endregion

        /// <summary>
        /// Decompress source data to an output stream
        /// </summary>
        /// <returns>True if the block was decompressed, false if it was empty or invalid</returns>
        public bool CopyTo(byte[] source, Stream dest)
            => CopyTo(new MemoryStream(source), dest);

        /// <summary>
        /// Decompress source data to an output stream
        /// </summary>
        /// <returns>True if the block was decompressed, false if it was empty or invalid</returns>
        /// <exception cref="InvalidDataException">
        /// Thrown if the signature does not match 0x4B43.
        /// </exception>
        public bool CopyTo(Stream source, Stream dest)
        {
            // Ignore unwritable streams
            if (!dest.CanWrite)
                return false;

            // Ignore if the end of the stream is reached
            if (source.Position >= source.Length)
                return false;

            // Validate the header
            var header = new BlockHeader();
            header.Signature = source.ReadUInt16LittleEndian();
            if (header.Signature != 0x4B43)
                throw new InvalidDataException(nameof(source));

            // zlib can't be given a dictionary here, so the history is
            // added as an uncompressed DEFLATE block before the data
            _input.SetLength(0);
            _input.Write(_storedHeader, 0, _storedHeader.Length);
            _input.Write(_buffer, 0, _blockSize);

            // The size of a compressed block is a 16-bit value in a cabinet
            byte[] block = new byte[ushort.MaxValue];
            int length = 0;
            int count;
            do
            {
                // A stream can return less data than requested
                count = source.Read(block, length, block.Length - length);
                length += count;
            } while (count > 0);

            _input.Write(block, 0, length);
            _input.Position = 0;

            // Fill the rest of an invalid block with zeros
            int end = DecompressBuffer(out bool valid);
            if (!valid || end == _buffer.Length)
            {
                valid = false;
                Array.Clear(_buffer, end, _buffer.Length - end);
                end = 2 * _blockSize;
            }

            // Write to output
            dest.Write(_buffer, _blockSize, end - _blockSize);

            // Save the history for rollover
            // A smaller block only replaces the start
            Array.Copy(_buffer, _blockSize, _buffer, 0, end - _blockSize);

            // Flush and return
            dest.Flush();
            return valid;
        }

        /// <summary>
        /// Decompress the input to the buffer
        /// </summary>
        /// <param name="valid">True if the input was decompressed without an error, false otherwise</param>
        /// <returns>Number of bytes in the buffer, including the history</returns>
        private int DecompressBuffer(out bool valid)
        {
            if (_useZlib)
            {
                try
                {
                    // The default buffer is much larger than a block, which is slow
                    var options = new CompressionOptions { Type = CompressionType.Decompress, LeaveOpen = true, BufferSize = _blockSize };
                    using var zlibStream = new DeflateStream(_input, options);

                    valid = true;
                    return zlibStream.Read(_buffer, 0, _buffer.Length);
                }
                catch (InvalidDataException)
                {
                    // The data before the error can be missing, so decompress the block again
                }
                catch (ZLibException)
                {
                    // The native library does not exist for this system or can't be loaded
                    _useZlib = false;
                }
            }

            // This implementation does not need the native library and keeps the data before an error
            var codec = new Deflate.ZlibCodec
            {
                InputBuffer = _input.ToArray(),
                AvailableBytesIn = (int)_input.Length,
                OutputBuffer = _buffer,
                AvailableBytesOut = _buffer.Length,
            };

            codec.InitializeInflate(expectRfc1950Header: false);
            try
            {
                valid = codec.Inflate(Deflate.FlushType.None) == Deflate.ZlibConstants.Z_STREAM_END;
            }
            catch (Deflate.ZlibException)
            {
                valid = false;
            }

            return (int)codec.TotalBytesOut;
        }
    }
}
