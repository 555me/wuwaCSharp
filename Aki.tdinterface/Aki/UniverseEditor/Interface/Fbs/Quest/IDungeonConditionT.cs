namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDungeonConditionT
{
	public EDungeonConditionType Type { get; set; }

	public int Count { get; set; }

	public bool IsExitDungeon { get; set; }

	public byte NullMask { get; set; }

	public IDungeonConditionT()
	{
		Type = EDungeonConditionType.DungeonSubType;
		Count = 0;
		IsExitDungeon = false;
		NullMask = 0;
	}
}
