namespace LootTable.LootTable;

public class LootTableObject : ILootTableObject
{
    public double Probability { get; set; }
    public bool IsUnique { get; set; }
    public bool IsAlwaysIncluded { get; set; }
    public bool IsEnabled { get; set; }
}
