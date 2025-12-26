namespace LootTable.LootTable;

public interface ILootTableObject
{
    double Probability { get; set; }
    bool IsUnique { get; set; }
    bool IsAlwaysIncluded { get; set; }
    bool IsEnabled { get; set; }

    void OnLootPreResultEvaluation()
    {

    }

    void OnLootHit()
    {

    }

    void OnLootPostResultEvaluation()
    {

    }
}
