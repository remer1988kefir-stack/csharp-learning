int[] measurement = new int[5];
for (int i = 0; i < measurement.Length; i++)
{
    Console.WriteLine($" Enter measurement {i + 1}:");
    measurement[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine("");
Console.WriteLine("===== MEASUREMENTS =====");
for (int i = 0; i < measurement.Length; i++)
{
    Console.WriteLine($" Measurement {i + 1}: {measurement[i]}");
}
