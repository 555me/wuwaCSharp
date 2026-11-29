namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDungeonIdConditionT
{
	public EDungeonConditionType Type { get; set; }

	public int Count { get; set; }

	public bool IsExitDungeon { get; set; }

	public int DungeonId { get; set; }

	public byte NullMask { get; set; }

	public IDungeonIdConditionT()
	{
		Type = EDungeonConditionType.DungeonSubType;
		Count = 0;
		IsExitDungeon = false;
		DungeonId = 0;
		NullMask = 0;
	}
}
