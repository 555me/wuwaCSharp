namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IChildQuestConditionT
{
	public int QuestId { get; set; }

	public int ChildQuestId { get; set; }

	public IChildQuestConditionT()
	{
		QuestId = 0;
		ChildQuestId = 0;
	}
}
