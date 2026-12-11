Console.WriteLine("===== TIME CONVERTER =====");
Console.WriteLine("Enter total seconds");
string? enter = Console.ReadLine();
bool isEndOfInput = enter == null;
if (isEndOfInput)
{
    return;
}
bool isValidNumber = int.TryParse(enter, out int startSeconds);
while  (!isValidNumber || startSeconds < 0)
{
    Console.WriteLine("Invalid input. Enter a non-negative integer:");
    enter = Console.ReadLine();
    isEndOfInput = enter == null;
    if (isEndOfInput)
    {
        return;
    }
    isValidNumber = int.TryParse(enter, out startSeconds);
}
const int SecondsInHour = 3600;
const int SecondsInMinute = 60;


int hours = startSeconds / SecondsInHour;
int hoursSeconds = hours * SecondsInHour;
int secondsLeft = startSeconds - hoursSeconds;
int minutes = secondsLeft / SecondsInMinute;
int seconds = secondsLeft - (minutes * SecondsInMinute);

Console.WriteLine("----- CONVERSION RESULT -----");
Console.WriteLine();
Console.WriteLine($"Total seconds: {startSeconds}");
Console.WriteLine($"Hours: {hours}");
Console.WriteLine($"Minutes: {minutes}");
Console.WriteLine($"Seconds:  {seconds}");
Console.WriteLine();
Console.WriteLine($"Duration: {hours:D2}:{minutes:D2}:{seconds:D2}");
Console.WriteLine();
Console.WriteLine("Conversion completed successfully.");





