Console.WriteLine("===== EXPENSE TRACKER =====");
Console.WriteLine("Enter expense (0 to finish):");

int count = 0;
decimal max = 0;
string? enter = Console.ReadLine();
if (enter == null)
{
    return;
}


bool success = decimal.TryParse(enter, out decimal expense);
decimal expenses = 0;
if (success && expense > 0)
{
    expenses = expense;
    count += 1;
    max = Math.Max(max, expense);
}
while (expense != 0 || !success)
{
    while (success && expense != 0 && expense > 0)
    {
        Console.WriteLine($"Enter expense (0 to finish):{expenses}");
        enter = Console.ReadLine();
        if (enter == null)
        {
            return;
        }
        success = decimal.TryParse(enter, out expense);
        if (success && expense > 0)
        {
            expenses += expense;
            count += 1;
            max = Math.Max(max, expense);
        }
        if (expense == 0)
        {
            break;
        }

    }
    while (!success || expense < 0)
    {
        Console.WriteLine("Invalid input. Please enter a valid expense (0 to finish):");
        enter = Console.ReadLine();
        if (enter == null)
        {
            return;
        }
        success = decimal.TryParse(enter, out expense);
        if (success && expense > 0)
        {
            expenses += expense;
            count += 1;
            max = Math.Max(max, expense);
        }
        if (expense == 0)
        {
            break;
        }
    }

}
Console.WriteLine("----- EXPENSE SUMMARY -----");
Console.WriteLine($"Total expenses: {expenses.ToString("F2")}");
Console.WriteLine($"Expense count: {count}");
Console.WriteLine($"Average expense: { (count > 0 ? expenses / count : 0).ToString("F2") }");
Console.WriteLine($"Maximum expense: {max.ToString("F2")}");
Console.WriteLine("Program completed successfully.");





