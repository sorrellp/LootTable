namespace LootTable.LootTable;

public class NullLootTableObject(double propability) : LootTableValue<object?>(propability)
{
    public override void OnLootHit()
    {
        Console.WriteLine("Null");
    }

    public override string ToString()
    {
        return "Null";
    }
}
