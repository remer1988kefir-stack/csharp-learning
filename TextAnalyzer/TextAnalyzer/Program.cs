bool repeat = true;
do
{
    Console.WriteLine("===== TEXT ANALYZER =====");
    string? enter = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(enter))
    {
        if (enter == null)
        {
            return;
        }
        Console.WriteLine("No input provided.");
        enter = Console.ReadLine();
    }
    int CountLetters(string input)
    {
        int count = 0;
        foreach (char c in input)
        {
            if (char.IsLetter(c))
            {
                count++;
            }
        }
        return count;
    }
    int Counter = CountLetters(enter);
    int DigitCount = enter.Count(char.IsDigit);
    int WhitespaceCount = enter.Count(char.IsWhiteSpace);

    Console.WriteLine($"You entered: {enter}");
    Console.WriteLine("");
    Console.WriteLine("===== ANALYSIS =====");
    Console.WriteLine($"Total length: {enter.Length}");
    Console.WriteLine($"Letter count: {Counter}");
    Console.WriteLine($"Digit count: {DigitCount}");
    Console.WriteLine($"Whitespace count: {WhitespaceCount}");
    Console.WriteLine($"Other: {enter.Length - Counter - DigitCount - WhitespaceCount}");
    Console.WriteLine("");
    Console.WriteLine($"Uppercase: {enter.ToUpper()}");
    Console.WriteLine($"Lowercase: {enter.ToLower()}");

    Console.WriteLine("Do you want to analyze another text? (y/n)");
    string? choice = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(choice) || (choice.ToLower().Trim() != "y" && choice.ToLower().Trim() != "n"))
    {
        if (choice == null)
        {
            return;
        }
        Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
        choice = Console.ReadLine();
    }

    repeat = choice.ToLower().Trim() == "y";
} while (repeat);