using Xunit;

namespace Session09.Tests
{
    public class FineCalculatorTests
    {
        private readonly global::FineCalculator _calculator;

        public FineCalculatorTests()
        {
            _calculator = new global::FineCalculator();
        }

        // Test 1: Addition
        [Fact]
        public void Add_ShouldReturnCorrectSum()
        {
            // Arrange
            int a = 10;
            int b = 5;

            // Act
            int result = _calculator.Add(a, b);

            // Assert
            Assert.Equal(15, result);
        }

        // Test 2: Addition should not return an incorrect result
        [Fact]
        public void Add_ShouldReturnNotEqual()
        {
            int result = _calculator.Add(10, 5);

            Assert.NotEqual(20, result);
        }

        // Test 3: Subtraction
        [Fact]
        public void Subtract_ShouldReturnCorrectDifference()
        {
            int result = _calculator.Subtract(10, 5);

            Assert.Equal(5, result);
        }

        // Test 4: Multiplication
        [Theory]
        [InlineData(4, 5, 20)]
        [InlineData(-3, 6, -18)]
        [InlineData(0, 9, 0)]
        public void Multiply_ShouldReturnCorrectResult(int a, int b, int expected)
        {
            int result = _calculator.Multiply(a, b);

            Assert.Equal(expected, result);
        }

        // Test 5: Multiplication should not return an incorrect result
        [Theory]
        [InlineData(4, 5, 15)]
        [InlineData(-3, 6, 18)]
        [InlineData(7, 2, 9)]
        public void Multiply_ShouldReturnNotEqual(int a, int b, int wrongResult)
        {
            int result = _calculator.Multiply(a, b);

            Assert.NotEqual(wrongResult, result);
        }

        // Test 6: Division by zero
        [Fact]
        public void Divide_ByZero_ShouldThrowException()
        {
            Assert.Throws<DivideByZeroException>(
                () => _calculator.Divide(10, 0)
            );
        }
    }
}