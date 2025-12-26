using LootTable.LootTable;
using System.Text.Json;

namespace LootTable;

public class Processor
{
    public void Process()
    {
        Console.WriteLine("How many loops?");
        var loops = int.Parse(Console.ReadLine());
        Console.WriteLine("How many drops on each loop?");
        var drops = int.Parse(Console.ReadLine());


        for (var i = 0; i < loops; i++)
        {
            var commonLootTable = new LootTable.LootTable
            {
                DropCount = 1,
                IsEnabled = true,
                Probability = 40,
                LootTableObjects = [
                    new LinenCloth(50),
                    new Armor("CommonGloves", 10),
                    new Armor("CommonCloak", 10),
                    new Weapon("CommonSword", 5)
                ]
            };

            var rareLootTable = new LootTable.LootTable
            {
                DropCount = 1,
                IsEnabled = true,
                Probability = 20,
                LootTableObjects = [
                    new NullLootTableObject(10),
                    new Armor("RareHelmet", 10),
                    new Armor("RareShoulder", 10),
                    new Armor("RarePants", 5),
                    new Weapon("The Sword of the Heavens", 5)
                    ]
            };

            var legendaryLootTable = new LootTable.LootTable
            {
                IsUnique = true,
                IsEnabled = true,
                DropCount = 1,
                Probability = 500,
                LootTableObjects = [
                    new NullLootTableObject(500) { IsEnabled = true },
                    new Weapon("Frostmourne", 10)
                    ]
            };

            var mainLootTable = new LootTable.LootTable
            {
                LootTableObjects = [new Gold(35), commonLootTable, rareLootTable, legendaryLootTable],
                DropCount = drops
            };

            var json = JsonSerializer.Serialize(mainLootTable);

            Console.WriteLine($"Loop {i + 1} ========================================\n");
            mainLootTable.Result.ToList().ForEach(o => Console.WriteLine(o.ToString()));
            Console.WriteLine("\n===============================================\n");
        }
    }
}

public class Gold : LootTableValue<int>
{
    public Gold(int probability) : base(probability)
    {
        Value = new Random().Next(1, 5);
        IsEnabled = true;
    }

    public override string ToString()
    {
        return $"{Value}g";
    }
}

public class LinenCloth : LootTableValue<int>
{
    public LinenCloth(int probability) : base(probability)
    {
        Value = new Random().Next(1, 3);
        IsEnabled = true;
    }

    public override string ToString()
    {
        return $"{Value} Linen Cloth";
    }
}

public class Weapon : LootTableCreateableObject
{
    public string Name;

    public Weapon(string name, double probability)
    {
        Probability = probability;
        Name = name;
        IsEnabled = true;
    }

    public override ILootTableObject CreateLootTableObject()
    {
        return new Weapon(Name, Probability);
    }

    public override string ToString()
    {
        return Name;
    }
}

public class Armor : LootTableCreateableObject
{
    public string Name;

    public Armor(string name, double probability)
    {
        Probability = probability;
        Name = name;
        IsEnabled = true;
    }

    public override ILootTableObject CreateLootTableObject()
    {
        return new Armor(Name, Probability);
    }

    public override string ToString()
    {
        return Name;
    }
}
