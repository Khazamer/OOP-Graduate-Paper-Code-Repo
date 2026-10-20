public struct PotionStats
{
    public int HealthRestore;
    public int Toxicity;

    public PotionStats(int health, int toxicity)
    {
        HealthRestore = health;
        Toxicity = toxicity;
    }
}

public class Transmuter
{
    public void Transmute(ref PotionStats stats)
    {
        int temp = stats.HealthRestore;
        stats.HealthRestore = -stats.Toxicity;
        stats.Toxicity = temp;
    }
}

public class Program
{
    public static void Main()
    {
        PotionStats myPotion = new(50, 10);
        Console.WriteLine($"Before: Health={myPotion.HealthRestore}, Toxicity={myPotion.Toxicity}");

        Transmuter transmuter = new();
        transmuter.Transmute(ref myPotion);

        Console.WriteLine($"After: Health={myPotion.HealthRestore}, Toxicity={myPotion.Toxicity}");
    }
}
