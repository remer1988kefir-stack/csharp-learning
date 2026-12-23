bool repeat = true;
List<int> measurements = new List<int>();
do
{
    Console.WriteLine("Enter measurement:");
    string? enter = Console.ReadLine();
    if (enter == null)
    {
        return;
    }
    bool success = int.TryParse(enter, out int measurement);
    while (!success)
    {
        Console.WriteLine("Invalid input. Please enter a valid integer.");
        if ((enter = Console.ReadLine()) == null)
        {
            return;
        }
        success = int.TryParse(enter, out measurement);
    }
    measurements.Add(measurement);

    Console.WriteLine("Continue? (y/n)");
    string? input;
    if ((input = Console.ReadLine()) == null)
    {
        return;
    }
    input = input.Trim().ToLower();
    while (input != "yes" && input != "y" && input != "no" && input != "n")
    {
        Console.WriteLine("Invalid input. Please enter 'yes/y' or 'no/n'.");
        if ((input = Console.ReadLine()?.Trim().ToLower()) == null)
        {
            return;
        }
    }
    repeat = input == "yes" || input == "y";
} while (repeat);

Console.WriteLine("===== MEASUREMENTS ==========");

for (int i = 0; i < measurements.Count; i++)
{
    Console.WriteLine($" Measurement {i + 1}: {measurements[i]}");
}
Console.WriteLine("");
Console.WriteLine("Total measurements: {0}", measurements.Count );

