using System;

namespace FbAPP.Converters
{

    // 1, 2, 3, 4, 5, .., 15
    // "1", "2", "Fizz", "4", "Buzz", ..., "FizzBuzz"
    public class FizzBuzzConverter
    {
        public static string Convert(int input)
        {
            if(input == 69)
            {
                throw new MemeDetectedException("Meme detected!");
            }
            if( input %15 == 0)
            {
                return "FizzBuzz";
            }
            if(input %3 == 0)
            {
                return "Fizz";
            }
            if(input %5 == 0)
            {
                return "Buzz";
            }
            return input.ToString();
        }
    }
}
