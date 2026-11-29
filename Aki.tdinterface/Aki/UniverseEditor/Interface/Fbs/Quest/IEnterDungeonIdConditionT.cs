namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnterDungeonIdConditionT
{
	public EDungeonConditionType Type { get; set; }

	public int DungeonId { get; set; }

	public IEnterDungeonIdConditionT()
	{
		Type = EDungeonConditionType.DungeonSubType;
		DungeonId = 0;
	}
}
