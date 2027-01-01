using System;
#if !NET7_0_OR_GREATER
using SabreTools.Numerics.Extensions;
#endif

namespace SabreTools.Text.Extensions
{
    public static class StringExtensions
    {
        #region Hash Normalization

        /// <summary>
        /// Normalize a CRC-16 string and pad to the correct size
        /// </summary>
        /// <remarks>4 characters long</remarks>
        public static string? NormalizeCRC16(this string? hash)
            => hash.NormalizeHashData(4);

        /// <summary>
        /// Normalize a CRC-32 string and pad to the correct size
        /// </summary>
        /// <remarks>8 characters long</remarks>
        public static string? NormalizeCRC32(this string? hash)
            => hash.NormalizeHashData(8);

        /// <summary>
        /// Normalize a CRC-64 string and pad to the correct size
        /// </summary>
        /// <remarks>16 characters long</remarks>
        public static string? NormalizeCRC64(this string? hash)
            => hash.NormalizeHashData(16);

        /// <summary>
        /// Normalize a MD2 string and pad to the correct size
        /// </summary>
        /// <remarks>32 characters long</remarks>
        public static string? NormalizeMD2(this string? hash)
            => hash.NormalizeHashData(32);

        /// <summary>
        /// Normalize a MD4 string and pad to the correct size
        /// </summary>
        /// <remarks>32 characters long</remarks>
        public static string? NormalizeMD4(this string? hash)
            => hash.NormalizeHashData(32);

        /// <summary>
        /// Normalize a MD5 string and pad to the correct size
        /// </summary>
        /// <remarks>32 characters long</remarks>
        public static string? NormalizeMD5(this string? hash)
            => hash.NormalizeHashData(32);

        /// <summary>
        /// Normalize a RIPEMD128 string and pad to the correct size
        /// </summary>
        /// <remarks>32 characters long</remarks>
        public static string? NormalizeRIPEMD128(this string? hash)
            => hash.NormalizeHashData(32);

        /// <summary>
        /// Normalize a RIPEMD160 string and pad to the correct size
        /// </summary>
        /// <remarks>40 characters long</remarks>
        public static string? NormalizeRIPEMD160(this string? hash)
            => hash.NormalizeHashData(40);

        /// <summary>
        /// Normalize a SHA-1 string and pad to the correct size
        /// </summary>
        /// <remarks>40 characters long</remarks>
        public static string? NormalizeSHA1(this string? hash)
            => hash.NormalizeHashData(40);

        /// <summary>
        /// Normalize a SHA-256 string and pad to the correct size
        /// </summary>
        /// <remarks>64 characters long</remarks>
        public static string? NormalizeSHA256(this string? hash)
            => hash.NormalizeHashData(64);

        /// <summary>
        /// Normalize a SHA-384 string and pad to the correct size
        /// </summary>
        /// <remarks>96 characters long</remarks>
        public static string? NormalizeSHA384(this string? hash)
            => hash.NormalizeHashData(96);

        /// <summary>
        /// Normalize a SHA-512 string and pad to the correct size
        /// </summary>
        /// <remarks>128 characters long</remarks>
        public static string? NormalizeSHA512(this string? hash)
            => hash.NormalizeHashData(128);

        /// <summary>
        /// Normalize a hash string and pad to the correct size
        /// </summary>
        public static string? NormalizeHashData(this string? hash, int expectedLength)
        {
            // If we have a known blank hash, return blank
            if (hash is null)
                return null;
            else if (hash == string.Empty || hash == "-" || hash == "_")
                return string.Empty;

            // Check to see if it's a "hex" hash
            hash = hash!.Trim().Replace("0x", string.Empty);

            // If we have a blank hash now, return blank
            if (string.IsNullOrEmpty(hash))
                return string.Empty;

            // If the hash shorter than the required length, pad it
            if (hash.Length < expectedLength)
                hash = hash.PadLeft(expectedLength, '0');

            // If the hash is longer than the required length, it's invalid
            else if (hash.Length > expectedLength)
                return string.Empty;

            // Now normalize the hash
            hash = hash.ToLowerInvariant();

            // Otherwise, make sure that every character is a proper match
            for (int i = 0; i < hash.Length; i++)
            {
                char c = hash[i];
#if NET7_0_OR_GREATER
                if (!char.IsAsciiHexDigit(c))
#else
                if (!c.IsAsciiHexDigit())
#endif
                {
                    hash = string.Empty;
                    break;
                }
            }

            return hash;
        }

        #endregion

        #region Optional Extensions

        /// <inheritdoc cref="string.Contains(string)"/>
        public static bool OptionalContains(this string? self, string value)
            => OptionalContains(self, value, StringComparison.Ordinal);

        /// <inheritdoc cref="string.Contains(string, StringComparison)"/>
        public static bool OptionalContains(this string? self, string value, StringComparison comparisonType)
        {
            if (self is null)
                return false;

#if NETFRAMEWORK || NETSTANDARD2_0
            return self.Contains(value);
#else
            return self.Contains(value, comparisonType);
#endif
        }

        /// <inheritdoc cref="string.EndsWith(string)"/>
        public static bool OptionalEndsWith(this string? self, string value)
            => OptionalEndsWith(self, value, StringComparison.Ordinal);

        /// <inheritdoc cref="string.EndsWith(string, StringComparison)"/>
        public static bool OptionalEndsWith(this string? self, string value, StringComparison comparisonType)
        {
            if (self is null)
                return false;

            return self.EndsWith(value, comparisonType);
        }

        /// <inheritdoc cref="string.Equals(string)"/>
        public static bool OptionalEquals(this string? self, string value)
            => OptionalEquals(self, value, StringComparison.Ordinal);

        /// <inheritdoc cref="string.Equals(string, StringComparison)"/>
        public static bool OptionalEquals(this string? self, string value, StringComparison comparisonType)
        {
            if (self is null)
                return false;

            return self.Equals(value, comparisonType);
        }

        /// <inheritdoc cref="string.StartsWith(string)"/>
        public static bool OptionalStartsWith(this string? self, string value)
            => OptionalStartsWith(self, value, StringComparison.Ordinal);

        /// <inheritdoc cref="string.StartsWith(string, StringComparison)"/>
        public static bool OptionalStartsWith(this string? self, string value, StringComparison comparisonType)
        {
            if (self is null)
                return false;

            return self.StartsWith(value, comparisonType);
        }

        #endregion
    }
}
