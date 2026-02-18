using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("\tString manipulation");
        Console.WriteLine("=============================");

        /*
         * Strings are immutable - methods return a NEW string.
        */

        // A simple starting point
        string word = "Hello";

        Print("Original", word);
        Print("Length", word.Length);
        Print("Uppercase", word.ToUpper());
        Print("Lowercase", word.ToLower());

        // Searching (useful for validation + filtering)
        Print("Contains \"ll\"", word.Contains("ll"));
        Print("Contains 'h'", word.Contains('h')); // case-sensitive (false for "Hello")
        Print("StartsWith 'H'", word.StartsWith('H'));
        Print("EndsWith \"llo\"", word.EndsWith("llo"));

        Console.WriteLine();

        /*
         * Whitespace trimming
         * A common real-world problem: user input has extra spaces.
         * We print '@' after the string so you can SEE trailing spaces.
         */
        string spacedWord = "     hello       ";

        Console.WriteLine("Whitespace demo (notice the '@'):");
        Console.Write(spacedWord); Console.WriteLine("@");

        Console.Write(spacedWord.TrimStart()); Console.WriteLine("@");
        Console.Write(spacedWord.TrimEnd()); Console.WriteLine("@");
        Console.Write(spacedWord.Trim()); Console.WriteLine("@");

        Console.WriteLine();

        /*
         * Replace + Substring
         * Replace swaps one piece of text for another.
         * Substring extracts a slice of the string.
         */
        string sentence = "Programming Course";

        Print("Sentence", sentence);

        string changed = sentence.Replace("Course", "Programme");
        Print("After Replace", changed);

        string firstThree = sentence.Substring(0, 3);
        Print("Substring(0, 3)", firstThree);

        Console.WriteLine();

        /*
         * Split
         * Turns one string into an array of strings.
         * Very common when parsing input.
         */
        string[] words = sentence.Split(' ');

        Print("Split count", words.Length);
        Print("First word", words[0]);
        Print("Second word", words[1]);


        // All together (string normalization in one flow)
        //
        // Idea:
        // 1) Normalize early (trim + lowercase) to create predictable data.
        // 2) Format specific fields for presentation (Title Case where appropriate).
        //
        // Input format: Name | Email | Location
        string cooked = "   JoHN   sMiTh   |  HELLO-world@example.COM   |  Oslo,  Norway  ";

        // 1) Normalize the entire line first.
        //    This removes casing chaos and gives us a consistent baseline.
        string normalizedLine = cooked.Trim().ToLowerInvariant();

        // 2) Split into fields and trim each field.
        //    Split returns string[], which also implements IEnumerable<string>.
        //    That allows us to use LINQ extension methods like Select.
        string[] fields = normalizedLine.Split('|', StringSplitOptions.TrimEntries);

        // 3) Name
        //    - Split into words (handles extra spaces)
        //    - RemoveEmptyEntries removes blank segments caused by multiple spaces
        //    - Select transforms each word (Select expects a Func<string, string>)
        //    - TitleCase is now safe because everything is already lowercase
        //    - Join rebuilds the full name
        string name = string.Join(" ",
            fields[0]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word =>
                    CultureInfo.InvariantCulture.TextInfo.ToTitleCase(word)
                )
        );

        // 4) Email
        //    Emails are typically stored and compared in lowercase.
        //    Because we normalized earlier, this is already correct.
        string email = fields[1];

        // 5) Location
        //    - Split by comma
        //    - Trim each part
        //    - TitleCase each location segment
        //    - Join back together
        string location = string.Join(", ",
            fields[2]
                .Split(',', StringSplitOptions.TrimEntries)
                .Select(part =>
                    CultureInfo.InvariantCulture.TextInfo.ToTitleCase(part)
                )
        );

        // Output
        Console.WriteLine($"Raw:      \"{cooked}\"");
        Console.WriteLine($"Name:     {name}");
        Console.WriteLine($"Email:    {email}");
        Console.WriteLine($"Location: {location}");
    }

    private static void Print(string parameterName, object valueToPrint)
    {
        Console.WriteLine($"{parameterName}: {valueToPrint}");
    }
}