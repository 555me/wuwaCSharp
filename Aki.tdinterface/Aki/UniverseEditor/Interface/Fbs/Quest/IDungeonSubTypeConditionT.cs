namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDungeonSubTypeConditionT
{
	public EDungeonConditionType Type { get; set; }

	public int Count { get; set; }

	public bool IsExitDungeon { get; set; }

	public EDungeonSubType DungeonSubType { get; set; }

	public byte NullMask { get; set; }

	public IDungeonSubTypeConditionT()
	{
		Type = EDungeonConditionType.DungeonSubType;
		Count = 0;
		IsExitDungeon = false;
		DungeonSubType = EDungeonSubType.Test;
		NullMask = 0;
	}
}
