bool repeat;
Console.WriteLine("===== Number Analyzer =====");
do
{
    Console.WriteLine("Enter an integer:");
    string? enter = Console.ReadLine();
    if (enter == null)
    {
        return;
    }
    bool success = long.TryParse(enter, out long number);
    if (!success || number > 3037000499 || number < -3037000499)
    {
        Console.WriteLine("Invalid input. Please enter a valid integer.");
        repeat = true;
        continue;
    }
    void Sign()
    {
        if (number > 0)
            Console.WriteLine("Sign: Positive");
        else if (number < 0)
            Console.WriteLine("Sign: Negative");
        else
            Console.WriteLine("Sign: Zero");
    }
    void Parity()
    {
        if (number % 2 == 0)
            Console.WriteLine("Parity: Even");
        else
            Console.WriteLine("Parity: Odd");
    }
    long Square(long a)
    {
        long square = a * a;
        return square;
    }
        void DigitSum()
    {
        int sum = 0;
        foreach (char digit in number.ToString())
        {
            if (char.IsDigit(digit))
            {
                sum += digit - '0';
            }
        }
        Console.WriteLine($"Digit sum: {sum}");
    }
    Sign();
    Parity();
    long square = Square(number);
    Console.WriteLine($"Square: {square}");
    DigitSum();

    Console.WriteLine("Analysis completed successfully.");
    Console.WriteLine();
    Console.WriteLine("Analyze another number?? (yes/no)");

    string? input;
    if ((input = Console.ReadLine()) == null)
    {
        return;
    }
    input = input.Trim().ToLower();

    repeat = input == "yes" || input == "y";
} while (repeat);