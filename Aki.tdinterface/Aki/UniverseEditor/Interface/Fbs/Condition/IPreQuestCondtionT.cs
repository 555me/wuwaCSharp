namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPreQuestCondtionT
{
	public EAccessQuestCondition Type { get; set; }

	public int PreQuest { get; set; }

	public IPreQuestCondtionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		PreQuest = 0;
	}
}
