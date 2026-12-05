namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IQuestPreConditionDungeonIdT
{
	public EQuestPreConditionDungeonType Type { get; set; }

	public int DungeonId { get; set; }

	public IQuestPreConditionDungeonIdT()
	{
		Type = EQuestPreConditionDungeonType.DungeonId;
		DungeonId = 0;
	}
}
