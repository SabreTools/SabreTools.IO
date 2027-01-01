using Xunit;

namespace SabreTools.Text.Extensions.Test
{
    public class StringExtensionsTests
    {
        #region NormalizeCRC16

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("12", "0012")]
        [InlineData("0x12", "0012")]
        [InlineData("12ABC", "")]
        [InlineData("0x12ABC", "")]
        [InlineData("12AB", "12ab")]
        [InlineData("0x12AB", "12ab")]
        [InlineData("aceg", "")]
        [InlineData("0xaceg", "")]
        public void NormalizeCRC16Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeCRC16();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeCRC32

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "00001234")]
        [InlineData("0x1234", "00001234")]
        [InlineData("1234ABCDE", "")]
        [InlineData("0x1234ABCDE", "")]
        [InlineData("1234ABCD", "1234abcd")]
        [InlineData("0x1234ABCD", "1234abcd")]
        [InlineData("abcdefgh", "")]
        [InlineData("0xabcdefgh", "")]
        public void NormalizeCRC32Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeCRC32();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeCRC64

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "0000000000001234")]
        [InlineData("0x1234", "0000000000001234")]
        [InlineData("1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD", "1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD", "1234abcd1234abcd")]
        [InlineData("abcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefgh", "")]
        public void NormalizeCRC64Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeCRC64();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeMD2

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "00000000000000000000000000001234")]
        [InlineData("0x1234", "00000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeMD2Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeMD2();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeMD4

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "00000000000000000000000000001234")]
        [InlineData("0x1234", "00000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeMD4Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeMD4();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeMD5

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "00000000000000000000000000001234")]
        [InlineData("0x1234", "00000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeMD5Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeMD5();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeRIPEMD128

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "00000000000000000000000000001234")]
        [InlineData("0x1234", "00000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeRIPEMD128Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeRIPEMD128();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeRIPEMD160

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "0000000000000000000000000000000000001234")]
        [InlineData("0x1234", "0000000000000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeRIPEMD160Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeRIPEMD160();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeSHA1

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "0000000000000000000000000000000000001234")]
        [InlineData("0x1234", "0000000000000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeSHA1Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeSHA1();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeSHA256

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "0000000000000000000000000000000000000000000000000000000000001234")]
        [InlineData("0x1234", "0000000000000000000000000000000000000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeSHA256Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeSHA256();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeSHA384

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001234")]
        [InlineData("0x1234", "000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeSHA384Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeSHA384();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeSHA512

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("-", "")]
        [InlineData("_", "")]
        [InlineData("0x", "")]
        [InlineData("1234", "00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001234")]
        [InlineData("0x1234", "00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001234")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCDE", "")]
        [InlineData("1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("0x1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD1234ABCD", "1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd1234abcd")]
        [InlineData("abcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        [InlineData("0xabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefghabcdefgh", "")]
        public void NormalizeSHA512Test(string? hash, string? expected)
        {
            string? actual = hash.NormalizeSHA512();
            Assert.Equal(expected, actual);
        }

        #endregion

        #region OptionalContains

        [Theory]
        [InlineData(null, "ANY", false)]
        [InlineData("", "ANY", false)]
        [InlineData("ANY", "ANY", true)]
        [InlineData("ANYTHING", "ANY", true)]
        [InlineData("THING", "ANY", false)]
        [InlineData("THINGANY", "ANY", true)]
        public void OptionalContainsTest(string? haystack, string needle, bool expected)
        {
            bool actual = haystack.OptionalContains(needle);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region OptionalEndsWith

        [Theory]
        [InlineData(null, "ANY", false)]
        [InlineData("", "ANY", false)]
        [InlineData("ANY", "ANY", true)]
        [InlineData("ANYTHING", "ANY", false)]
        [InlineData("THING", "ANY", false)]
        [InlineData("THINGANY", "ANY", true)]
        public void OptionalEndsWithTest(string? haystack, string needle, bool expected)
        {
            bool actual = haystack.OptionalEndsWith(needle);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region OptionalEquals

        [Theory]
        [InlineData(null, "ANY", false)]
        [InlineData("", "ANY", false)]
        [InlineData("ANY", "ANY", true)]
        [InlineData("ANYTHING", "ANY", false)]
        [InlineData("THING", "ANY", false)]
        [InlineData("THINGANY", "ANY", false)]
        public void OptionalEqualsTest(string? haystack, string needle, bool expected)
        {
            bool actual = haystack.OptionalEquals(needle);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region OptionalStartsWith

        [Theory]
        [InlineData(null, "ANY", false)]
        [InlineData("", "ANY", false)]
        [InlineData("ANY", "ANY", true)]
        [InlineData("ANYTHING", "ANY", true)]
        [InlineData("THING", "ANY", false)]
        [InlineData("THINGANY", "ANY", false)]
        public void OptionalStartsWithTest(string? haystack, string needle, bool expected)
        {
            bool actual = haystack.OptionalStartsWith(needle);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region NormalizeCharacters

        // TODO: Write tests for NormalizeCharacters

        #endregion

        #region RemoveUnicodeCharacters

        [Theory]
        [InlineData(null, "")]
        [InlineData("", "")]
        [InlineData("Ā", "")]
        public void RemoveUnicodeCharactersTest(string? input, string expected)
        {
            string? actual = input.RemoveUnicodeCharacters();
            Assert.Equal(expected, actual);
        }

        #endregion
    }
}
