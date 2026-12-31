using System;
using System.IO;
using SabreTools.IO.Compression.MSZIP;
using SabreTools.IO.Extensions;
using Xunit;

namespace SabreTools.IO.Compression.Test
{
    public class MSZIPTests
    {
        [Fact]
        public void DecompressorTest()
        {
            // Testing Note: This is a fake file that has multiple blocks
            // sequentially. In real cabinet files, these are embedded in
            // CFDATA blocks.
            string path = Path.Combine(Environment.CurrentDirectory, "TestData", "test-archive.msz");
            byte[] inputBytes = File.ReadAllBytes(path);
            var input = new MemoryStream(inputBytes);
            var output = new MemoryStream();

            var decompressor = Decompressor.Create();
            input.SeekIfPossible(0x0000);
            decompressor.CopyTo(input, output);
            input.SeekIfPossible(0x3969);
            decompressor.CopyTo(input, output);

            // The second block is the last one and has only 5702 bytes
            Assert.Equal(0x8000 + 5702, output.Length);
        }

        [Fact]
        public void DecompressorShortDistanceCodeAtEndTest()
        {
            // One dynamic deflate block with 778 bytes of 'A'. The last match has a
            // 1-bit distance code, followed by a 2-bit end of block code and 1 bit
            // of padding, fewer than the 6 bits of the longest distance code
            byte[] block =
            [
                0x43, 0x4B, 0xED, 0xC6, 0x81, 0x01, 0xC0, 0x30, 0x0C, 0xC3, 0xA0,
                0xDB, 0xF4, 0xFF, 0x53, 0xD2, 0x21, 0x42, 0x4E, 0x37, 0xB6, 0x45,
            ];

            var output = new MemoryStream();
            var decompressor = Decompressor.Create();
            decompressor.CopyTo(block, output);

            byte[] data = output.ToArray();
            for (int i = 0; i < 778; i++)
            {
                Assert.Equal(0x41, data[i]);
            }
        }

        [Fact]
        public void DecompressorShortLiteralCodeAtEndTest()
        {
            // One dynamic deflate block with 518 bytes of 'A'. The last literal has a
            // 1-bit code, followed by a 2-bit end of block code and 5 bits of padding,
            // fewer than the 9 bits of the longest literal/length code
            byte[] block =
            [
                0x43, 0x4B, 0xED, 0xC1, 0x01, 0x82, 0xE4, 0x30, 0x0C, 0xC3, 0xB0, 0xB7,
                0xE1, 0xFF, 0x9F, 0xA2, 0x9C, 0xCE, 0xDE, 0x2B, 0x0E, 0xF0, 0xDF, 0x7F,
                0x02,
            ];

            var output = new MemoryStream();
            var decompressor = Decompressor.Create();
            decompressor.CopyTo(block, output);

            byte[] data = output.ToArray();
            for (int i = 0; i < 518; i++)
            {
                Assert.Equal(0x41, data[i]);
            }
        }

        [Fact]
        public void DecompressorFullHistoryTest()
        {
            // First block: 32 KiB of data in a stored deflate block
            byte[] first = new byte[7 + 0x8000];
            first[0] = 0x43;
            first[1] = 0x4B;
            first[2] = 0x01;
            first[3] = 0x00;
            first[4] = 0x80;
            first[5] = 0xFF;
            first[6] = 0x7F;
            for (int i = 0; i < 0x8000; i++)
            {
                first[7 + i] = (byte)((i % 251) + 1);
            }

            // Second block: one match of 258 bytes at a distance of 32768,
            // which starts with the first byte of the first block
            byte[] second = [0x43, 0x4B, 0x1B, 0xBD, 0xFF, 0x1F, 0x00];

            var output = new MemoryStream();
            var decompressor = Decompressor.Create();
            decompressor.CopyTo(first, output);
            decompressor.CopyTo(second, output);

            byte[] data = output.ToArray();
            for (int i = 0; i < 258; i++)
            {
                Assert.Equal(data[i], data[0x8000 + i]);
            }
        }

        [Fact]
        public void DecompressorSmallBlockTest()
        {
            // First block: 32 KiB of data in a stored deflate block
            byte[] first = new byte[7 + 0x8000];
            first[0] = 0x43;
            first[1] = 0x4B;
            first[2] = 0x01;
            first[3] = 0x00;
            first[4] = 0x80;
            first[5] = 0xFF;
            first[6] = 0x7F;
            for (int i = 0; i < 0x8000; i++)
            {
                first[7 + i] = (byte)((i % 251) + 1);
            }

            // Second block: one stored byte
            byte[] second = [0x43, 0x4B, 0x01, 0x01, 0x00, 0xFE, 0xFF, 0x00];

            // Third block: one match of 258 bytes at a distance of 32768. The second
            // block has replaced only the first byte of the history
            byte[] third = [0x43, 0x4B, 0x1B, 0xBD, 0xFF, 0x1F, 0x00];

            var output = new MemoryStream();
            var decompressor = Decompressor.Create();
            Assert.True(decompressor.CopyTo(first, output));
            Assert.True(decompressor.CopyTo(second, output));
            Assert.True(decompressor.CopyTo(third, output));

            byte[] data = output.ToArray();
            Assert.Equal(0x8000 + 1 + 258, data.Length);
            Assert.Equal(0x00, data[0x8000]);
            Assert.Equal(0x00, data[0x8001]);
            for (int i = 1; i < 258; i++)
            {
                Assert.Equal(data[i], data[0x8001 + i]);
            }
        }

        [Fact]
        public void DecompressorTruncatedBlockTest()
        {
            string path = Path.Combine(Environment.CurrentDirectory, "TestData", "test-archive.msz");
            byte[] inputBytes = File.ReadAllBytes(path);

            // Only the first 4 KiB of the block
            byte[] truncated = new byte[0x1000];
            Array.Copy(inputBytes, truncated, truncated.Length);

            var output = new MemoryStream();
            var decompressor = Decompressor.Create();
            Assert.True(decompressor.CopyTo(inputBytes, output));
            Assert.False(decompressor.CopyTo(truncated, output));

            // The data before the end is kept, the rest is filled with zeros
            byte[] data = output.ToArray();
            Assert.Equal(2 * 0x8000, data.Length);
            for (int i = 0; i < 0x1000; i++)
            {
                Assert.Equal(data[i], data[0x8000 + i]);
            }

            Assert.NotEqual(0x00, data[0x7FFF]);
            Assert.Equal(0x00, data[0xFFFF]);
        }

        [Fact]
        public void DecompressorInvalidBlockTest()
        {
            // 24 KiB of data in a stored deflate block, followed by an invalid block type
            byte[] input = new byte[7 + 0x6000 + 1];
            input[0] = 0x43;
            input[1] = 0x4B;
            input[2] = 0x00;
            input[3] = 0x00;
            input[4] = 0x60;
            input[5] = 0xFF;
            input[6] = 0x9F;
            for (int i = 0; i < 0x6000; i++)
            {
                input[7 + i] = (byte)((i % 251) + 1);
            }

            input[7 + 0x6000] = 0x07;

            var output = new MemoryStream();
            Assert.False(Decompressor.Create().CopyTo(input, output));

            // The data before the error is kept, the rest is filled with zeros
            byte[] expected = new byte[0x8000];
            Array.Copy(input, 7, expected, 0, 0x6000);
            Assert.Equal(expected, output.ToArray());
        }

        [Fact]
        public void DecompressorTooLargeBlockTest()
        {
            // 32 KiB of data in a stored deflate block, followed by another one with one byte
            byte[] input = new byte[7 + 0x8000 + 6];
            input[0] = 0x43;
            input[1] = 0x4B;
            input[2] = 0x00;
            input[3] = 0x00;
            input[4] = 0x80;
            input[5] = 0xFF;
            input[6] = 0x7F;
            for (int i = 0; i < 0x8000; i++)
            {
                input[7 + i] = (byte)((i % 251) + 1);
            }

            input[7 + 0x8000] = 0x01;
            input[7 + 0x8001] = 0x01;
            input[7 + 0x8002] = 0x00;
            input[7 + 0x8003] = 0xFE;
            input[7 + 0x8004] = 0xFF;
            input[7 + 0x8005] = 0x01;

            var output = new MemoryStream();
            Assert.False(Decompressor.Create().CopyTo(input, output));

            byte[] expected = new byte[0x8000];
            Array.Copy(input, 7, expected, 0, 0x8000);
            Assert.Equal(expected, output.ToArray());
        }

        [Fact]
        public void DecompressorPartialReadTest()
        {
            string path = Path.Combine(Environment.CurrentDirectory, "TestData", "test-archive.msz");
            byte[] inputBytes = File.ReadAllBytes(path);

            var expected = new MemoryStream();
            Assert.True(Decompressor.Create().CopyTo(inputBytes, expected));

            var output = new MemoryStream();
            Assert.True(Decompressor.Create().CopyTo(new PartialReadStream(inputBytes), output));
            Assert.Equal(expected.ToArray(), output.ToArray());
        }

        /// <summary>
        /// Stream that returns at most 1000 bytes per read
        /// </summary>
        private class PartialReadStream(byte[] buffer) : MemoryStream(buffer)
        {
            /// <inheritdoc/>
            public override int Read(byte[] buffer, int offset, int count)
                => base.Read(buffer, offset, Math.Min(count, 1000));
        }
    }
}
