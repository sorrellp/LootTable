namespace LootTable.LootTable;

public interface ILootTableObjectCreator
{
    ILootTableObject CreateLootTableObject();
}

public class LootTableCreateableObject : LootTableObject, ILootTableObjectCreator
{
    public virtual ILootTableObject CreateLootTableObject()
    {
        return (ILootTableObject)Activator.CreateInstance(GetType())!;
    }
}
