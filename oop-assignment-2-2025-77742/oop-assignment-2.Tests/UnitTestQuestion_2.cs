
namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_2
    {
        private const bool isFirstTimeCustomer = true;
        [Theory(DisplayName = "1.B. Calculation and Exception Handling Tests")]
        [InlineData("Gold", true, 0.15)] // Gold with valid discount
        [InlineData("Gold", false, 0.10)]// Gold without valid discount
        [InlineData("Silver", true, 0.08)] // Silver with valid discount
        [InlineData("Silver", false, 0.05)] // Silver without valid discount
        [InlineData("Bronze", true, 0.02)] // Bronze with valid discount
        [InlineData("Bronze", false, 0.00)]// Bronze without valid discount
        
        public void GetDiscountRefactored_ShouldReturnCorrectDiscount(
            string membershipLevel,
            double expectedDiscount)

        {

        
            //Arrange
            var logic = new ExamQuestion1();
            double actualDiscount = logic.GetDiscountRefactored(membershipLevel, isFirstTimeCustomer);

            Assert.Equal(expectedDiscount, actualDiscount, 4);
        }

        private class ExamQuestion1
        {
            public ExamQuestion1()
            {
            }

            internal double GetDiscountRefactored(string membershipLevel, bool isFirstTimeCustomer)
            {
                throw new NotImplementedException();
            }
        }
    }
}
