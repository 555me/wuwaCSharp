namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPreChildQuestCondtionT
{
	public EAccessQuestCondition Type { get; set; }

	public IChildQuestConditionT PreChildQuest { get; set; }

	public IPreChildQuestCondtionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		PreChildQuest = null;
	}
}
