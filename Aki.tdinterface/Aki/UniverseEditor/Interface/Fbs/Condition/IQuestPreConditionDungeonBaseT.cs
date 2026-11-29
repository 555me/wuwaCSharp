namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IQuestPreConditionDungeonBaseT
{
	public EQuestPreConditionDungeonType Type { get; set; }

	public IQuestPreConditionDungeonBaseT()
	{
		Type = EQuestPreConditionDungeonType.DungeonId;
	}
}
