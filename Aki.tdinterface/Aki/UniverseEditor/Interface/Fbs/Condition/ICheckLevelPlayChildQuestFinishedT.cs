namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckLevelPlayChildQuestFinishedT
{
	public ECondition Type { get; set; }

	public int ChildQuestId { get; set; }

	public ECompare Compare { get; set; }

	public ICheckLevelPlayChildQuestFinishedT()
	{
		Type = ECondition.CompareVar;
		ChildQuestId = 0;
		Compare = ECompare.Eq;
	}
}
