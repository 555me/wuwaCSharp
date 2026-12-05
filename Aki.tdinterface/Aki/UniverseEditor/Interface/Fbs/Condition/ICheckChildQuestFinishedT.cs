namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckChildQuestFinishedT
{
	public ECondition Type { get; set; }

	public int QuestId { get; set; }

	public int ChildQuestId { get; set; }

	public ECompare Compare { get; set; }

	public byte NullMask { get; set; }

	public ICheckChildQuestFinishedT()
	{
		Type = ECondition.CompareVar;
		QuestId = 0;
		ChildQuestId = 0;
		Compare = ECompare.Eq;
		NullMask = 0;
	}
}
