using Xunit;

namespace OldPhonePad_IRON.Tests
{
    public class OldPhonePadTests
    {
        [Theory]
        [InlineData("4433555 555666#", "HELLO")]
        [InlineData("8 8877766444664#", "TURNING")]
        [InlineData("444777666 66#", "IRON")]
        [InlineData("999337777#", "YES")]
        public void ShouldConvertInputToText(string input, string expected)
        {
            // Act
            var result = OldPhonePad.OldPhonePadConvert(input);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
