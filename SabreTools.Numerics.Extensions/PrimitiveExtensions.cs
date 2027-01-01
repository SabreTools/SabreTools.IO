namespace SabreTools.Numerics.Extensions
{
    public static class PrimitiveExtensions
    {
        /// <summary>
        /// Returns the human-readable file size for an arbitrary, 64-bit file size
        /// The default format is "0.### XB", e.g. "4.2 KB" or "1.434 GB".
        /// </summary>
        /// <link>http://www.somacon.com/p576.php</link>
        /// <remarks>This uses 1024-byte partitions, not 1000-byte</remarks>
        public static string GetBytesReadable(this long input)
        {
            // Get absolute value
            long absolute_i = input < 0 ? -input : input;

            // Determine the suffix and readable value
            string suffix;
            double readable;
            if (absolute_i >= 0x1000_0000_0000_0000) // Exabyte
            {
                suffix = "EB";
                readable = input >> 50;
            }
            else if (absolute_i >= 0x4_0000_0000_0000) // Petabyte
            {
                suffix = "PB";
                readable = input >> 40;
            }
            else if (absolute_i >= 0x100_0000_0000) // Terabyte
            {
                suffix = "TB";
                readable = input >> 30;
            }
            else if (absolute_i >= 0x4000_0000) // Gigabyte
            {
                suffix = "GB";
                readable = input >> 20;
            }
            else if (absolute_i >= 0x10_0000) // Megabyte
            {
                suffix = "MB";
                readable = input >> 10;
            }
            else if (absolute_i >= 0x400) // Kilobyte
            {
                suffix = "KB";
                readable = input;
            }
            else
            {
                return input.ToString("0 B"); // Byte
            }

            // Divide by 1024 to get fractional value
            readable /= 1024;

            // Return formatted number with suffix
            return readable.ToString("0.### ") + suffix;
        }
    }
}
