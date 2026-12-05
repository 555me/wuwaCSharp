namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPreChildQuestT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public IChildQuestConditionT PreChildQuest { get; set; }

	public IPreChildQuestT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		PreChildQuest = null;
	}
}
