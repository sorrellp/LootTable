using LootTable.Randomizer;

namespace LootTable.LootTable;

public interface ILootTable : ILootTableObject
{
    int DropCount { get; set; }
    IEnumerable<ILootTableObject> LootTableObjects { get; }
    IEnumerable<ILootTableObject> Result { get; }
}

public class LootTable : ILootTable
{
    public IEnumerable<ILootTableObject> LootTableObjects { get; set; } = [];
    public int DropCount { get; set; }
    public IEnumerable<ILootTableObject> Result => GetResult();
    public double Probability { get; set; }
    public bool IsUnique { get; set; }
    public bool IsAlwaysIncluded { get; set; }
    public bool IsEnabled { get; set; }

    public void OnLootHit()
    {

    }

    public void OnLootPostResultEvaluation()
    {

    }

    public void OnLootPreResultEvaluation()
    {

    }

    private List<ILootTableObject> GetResult()
    {
        var returnValues = new List<ILootTableObject>();
        var uniqueDrops = new List<ILootTableObject>();

        LootTableObjects.ToList().ForEach(o => o.OnLootPreResultEvaluation());

        foreach (var drop in LootTableObjects.Where(o => o.IsAlwaysIncluded && o.IsEnabled))
        {
            AddToResult(drop);
        }

        var remainingDrops = DropCount - returnValues.Count;
        if (remainingDrops <= 0)
        {
            returnValues.ForEach(o => o.OnLootPostResultEvaluation());
            return returnValues; 
        }

        for (int i = 0; i < remainingDrops; i++)
        {
            var droppables = LootTableObjects.Where(o => o.IsEnabled && !o.IsAlwaysIncluded);

            var hitValue = LootRandomizer.GetDoubleValue(droppables.Sum(o => o.Probability));
            var runningValue = 0.0;
            foreach (var drop in droppables)
            {
                runningValue += drop.Probability;
                if (hitValue < runningValue)
                {
                    AddToResult(drop);
                    break;
                }
            }
        }

        returnValues.ForEach(o => o.OnLootPostResultEvaluation());
        return returnValues;

        void AddToResult(ILootTableObject drop)
        {
            if (drop.IsUnique && uniqueDrops.Contains(drop))
            {
                return;
            }

            if (drop.IsUnique)
            {
                uniqueDrops.Add(drop);
            }

            if (drop is NullLootTableObject)
            {
                drop.OnLootHit();
                return;
            }

            if (drop is ILootTable subTable)
            {
                returnValues.AddRange(subTable.Result);
                return;
            }

            returnValues.Add(drop is ILootTableObjectCreator creator ? creator.CreateLootTableObject() : drop);

            drop.OnLootHit();
        }
    }
}

