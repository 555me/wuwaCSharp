namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IDungeonQuestPreConditionT
{
	public EAccessQuestCondition Type { get; set; }

	public IQuestPreConditionDungeonIdT Dungeon { get; set; }

	public IDungeonQuestPreConditionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		Dungeon = null;
	}
}
