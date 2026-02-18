using FbAPP.Converters;

namespace FizzBuzzTest.Converters
{
    public class FizzBuzzConverterTests
    {
        /*
         * Unit Tests = Clients of your code.
         * 
         * This project CONSUMES FizzBuzzConverter.
         * It does not know implementation details.
         * It only verifies observable behavior.
         *
         * We follow AAA:
         * Arrange -> Act -> Assert
         *
         * Naming convention:
         * MethodName_Conditions_ExpectedOutcome
         */

        // 1 -> "1"
        [Fact]
        public void Convert_NonFizzBuzzNumber_ShouldReturnNumberAsString()
        {
            // Arrange
            int input = 1;
            string expected = "1";

            // Act
            string actual = FizzBuzzConverter.Convert(input);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Convert_FizzNumber_ShouldReturnFizz()
        {
            // Arrange
            int input = 3;
            string expected = "Fizz";

            // Act
            string actual = FizzBuzzConverter.Convert(input);

            // Assert
            Assert.Equal(expected, actual);
        }

        /*
         * Theory = Same behavior, multiple inputs.
         *
         * We are testing the "Buzz rule".
         * The logic is identical for all multiples of 5.
         */
        [Theory]
        [InlineData(5)]
        [InlineData(10)]
        public void Convert_BuzzNumber_ShouldReturnBuzz(int input)
        {
            // Arrange
            string expected = "Buzz";

            // Act
            string actual = FizzBuzzConverter.Convert(input);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Convert_FizzBuzzNumber_ShouldReturnFizzBuzz()
        {
            // Arrange
            int input = 15;
            string expected = "FizzBuzz";

            // Act
            string actual = FizzBuzzConverter.Convert(input);

            // Assert
            Assert.Equal(expected, actual);
        }

        /*
         * Exception testing is different from normal result testing.
         *
         * If we simply called:
         *
         *     FizzBuzzConverter.Convert(69);
         *
         * The exception would bubble up and CRASH the test runner.
         *
         * Assert.Throws works by:
         * 1. Accepting a delegate (a function reference).
         * 2. Executing that function internally.
         * 3. Catching the exception.
         * 4. Verifying its type.
         *
         * That is why we pass:
         *
         *     () => FizzBuzzConverter.Convert(input)
         *
         * The () => creates a lambda expression.
         * This is NOT calling the method immediately.
         * It is creating a small function that CAN be executed.
         *
         * If we wrote:
         *
         *     Assert.Throws<MemeDetectedException>(
         *         FizzBuzzConverter.Convert(input)
         *     );
         *
         * The method would execute BEFORE Assert.Throws sees it,
         * and the test would crash.
         *
         * The lambda delays execution. Like a callback.
         */
        [Fact]
        public void Convert_MemeDetected_ShouldThrowMemeDetectedExceptionWithMessage()
        {
            // Arrange
            int input = 69;
            string expectedMessage = "Meme detected!";

            // Act
            MemeDetectedException exception =
                Assert.Throws<MemeDetectedException>(
                    () => FizzBuzzConverter.Convert(input)
                );

            // Assert
            Assert.Equal(expectedMessage, exception.Message);
        }

        /*
         * This Theory demonstrates that we can combine everything
         * into one data-driven test.
         *
         * HOWEVER:
         * In real projects, we often keep rules separated
         * (Fizz, Buzz, FizzBuzz, Exceptions)
         * because failure messages become clearer.
         *
         * When this test fails, we only know:
         * "Some input in the suite failed."
         *
         * When smaller tests fail, we know exactly which rule broke.
         */
        [Theory]
        [InlineData(1, "1")]
        [InlineData(3, "Fizz")]
        [InlineData(5, "Buzz")]
        [InlineData(15, "FizzBuzz")]
        public void Convert_FullSuite_ShouldReturnExpectedResults(int input, string expected)
        {
            // Act
            string actual = FizzBuzzConverter.Convert(input);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}
