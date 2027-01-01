using Xunit;

namespace SabreTools.Text.Extensions.Test
{
    public class TextHelperTests
    {
        #region NormalizeCharacters

        // TODO: Write tests for NormalizeCharacters

        #endregion

        #region RemovePathUnsafeCharacters

        [Theory]
        [InlineData(null, "")]
        [InlineData("", "")]
        [InlineData("\0", "")]
        public void RemovePathUnsafeCharactersTest(string? input, string expected)
        {
            string? actual = TextHelper.RemovePathUnsafeCharacters(input);
            Assert.Equal(expected, actual);
        }

        #endregion

        #region RemoveUnicodeCharacters

        [Theory]
        [InlineData(null, "")]
        [InlineData("", "")]
        [InlineData("Ā", "")]
        public void RemoveUnicodeCharactersTest(string? input, string expected)
        {
            string? actual = TextHelper.RemoveUnicodeCharacters(input);
            Assert.Equal(expected, actual);
        }

        #endregion
    }
}
