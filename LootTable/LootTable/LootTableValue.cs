namespace LootTable.LootTable;

public interface ILootTableValue<T> : ILootTableObject
{
    T Value { get; set; }
}

public class LootTableValue<T>(double propability) : ILootTableValue<T?>
{
    public T? Value { get; set; }
    public double Probability { get; set; } = propability;
    public bool IsUnique { get; set; }
    public bool IsAlwaysIncluded { get; set; }
    public bool IsEnabled { get; set; }

    public virtual void OnLootHit()
    {

    }
}
