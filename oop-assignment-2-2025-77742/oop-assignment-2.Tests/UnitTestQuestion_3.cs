namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_3
    {
        
        [Theory(DisplayName = "3. Cálculo e Arredondamento de Média")]
        [InlineData(new int[] { 5, 4, 4, 5, 3 }, 4.2)]// Test case 1 (21/5 = 4.2)
        [InlineData(new int[] { 5, 5, 5, 4 }, 4.8)]// Test case 2 (19/4 = 4.75 -> 4.8)
        [InlineData(new int[] { 1, 2, 3 }, 2.0)]// Test case 3 (6/3 = 2.0)
        [InlineData(new int[] { 3, 3, 3, 3, 3, 3, 3 }, 3.0)]// Test case 4 (21/7 = 3.0)

        public void CalculateAverageRating_ShouldReturnCorrectAverageRoundedToOneDecimal(int[] ratingsArray, double expectedAverage)()
        {
            var logic = new ExamQuestion3();
            var ratings = new List<int>(ratingsArray);

            double actualAverage = logic.CalculateAverageRating(ratings).Value;

            Assert.Equal(expectedAverage, actualAverage, 3);

        }

    
        [Fact(DisplayName = "3. Tratamento de Lista Vazia")]
        public void CalculateAverageRating_ShouldReturnNull_WhenRatingsListIsEmpty()
        {
            // Arrange
            var logic = new ExamQuestion3();
            var emptyRatings = new List<int>();// Empty list

            double? result = logic.CalculateAverageRating(emptyRatings);

            Assert.Null(result);
        }

        [Fact(DisplayName = "3. Tratamento de Lista Nula")]
        public void CalculateAverageRating_ShouldReturnNull_WhenRatingsListIsNull()
        {
            ar logic = new ExamQuestion3();
            List<int> nullRatings = null;// Null list

            double? result = logic.CalculateAverageRating(nullRatings);

            Assert.Null(result);
        }
    }
}

