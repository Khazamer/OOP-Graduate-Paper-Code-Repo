// double uses binary floating point, so this sum is not exactly 0.3.
Console.WriteLine($"double 0.1 + 0.2 = {0.1d + 0.2d}");

// decimal represents these base-10 values exactly.
decimal decimalSum = 0.1m + 0.2m;
Console.WriteLine($"decimal 0.1 + 0.2 = {decimalSum}");

decimal tax = 10.05m * 0.10m;
Console.WriteLine(
    $"10% tax on 10.05, rounded to 2 places = {Math.Round(tax, 2, MidpointRounding.AwayFromZero):F2}");

// C# byte is unsigned, so it directly stores the full 0-255 RGB channel range.
byte redChannel = 200;
Console.WriteLine($"Unsigned RGB channel = {redChannel}");
