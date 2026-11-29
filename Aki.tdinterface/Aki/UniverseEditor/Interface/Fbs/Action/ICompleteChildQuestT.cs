namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICompleteChildQuestT
{
	public int QuestId { get; set; }

	public int NodeId { get; set; }

	public ICompleteChildQuestT()
	{
		QuestId = 0;
		NodeId = 0;
	}
}
