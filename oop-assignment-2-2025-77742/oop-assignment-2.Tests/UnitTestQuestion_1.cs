using System.Security.Cryptography.X509Certificates;

namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_1
    {
        public static class IrishMobileValidator
        {
            private static readonly string[] ValidPrefixes = { "083", "085", "089" };
            public static bool IsValidIrishMobile(string mobileNumber)
            {
                if (string.IsNullOrEmpty(mobileNumber) || mobileNumber.Length != 10)
                {
                    return false;
                }
                if (!long.TryParse(mobileNumber, out _))
                {
                    return false;
                }
                string prefix = mobileNumber.Substring(0, 3);
                return Array.Exists(ValidPrefixes, p => p == prefix);
            }
        }
        [Theory(DisplayName = "1.A. Validate Irish Mobile Numbers")]
        [InlineData("0831234567")] // prefix 083 valid
        [InlineData("0859876543")] // prefix 085 valid
        [InlineData("0891122334")] // prefix 089 valid

              
        public static void IsValidIrishMobile_ShouldReturnTrue_ForValid10DigitNumbers(string mobileNumber)
        {
           
            bool isValid = IrishMobileValidator.IsValidIrishMobile(mobileNumber);
            Assert.True(isValid, $"O number '{mobileNumber}' should be considereted valid.");

        }

        [Theory(DisplayName = "1.A invalid Irish Mobile Numbers")]
        [InlineData("0871234567")] // prefix 087 invalid
        [InlineData("083123456")] // only 9 digits invalid
        [InlineData("08912345678")] // 11 digits invalid
        [InlineData("083 1234567")] // space invalid
        [InlineData("abcde12345")] // letters invalid
        [InlineData(null)] // null invalid
        [InlineData("")] // empty string invalid

        public static void IsValidIrishMobile_ShouldReturnFalse_ForInvalidNumbersAndFormat(string mobileNumber)
            {
            bool isValid = IrishMobileValidator.IsValidIrishMobile(mobileNumber);
            Assert.False(isValid, $"O number '{mobileNumber}' should be considereted invalid.");
        }


    }
}
