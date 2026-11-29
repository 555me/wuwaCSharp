namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IBaseAccessQuestConditionT
{
	public EAccessQuestCondition Type { get; set; }

	public IBaseAccessQuestConditionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
	}
}
