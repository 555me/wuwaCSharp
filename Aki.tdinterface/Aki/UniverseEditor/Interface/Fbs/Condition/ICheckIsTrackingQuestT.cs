namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsTrackingQuestT
{
	public ECondition Type { get; set; }

	public int QuestId { get; set; }

	public bool IsTracking { get; set; }

	public ICheckIsTrackingQuestT()
	{
		Type = ECondition.CompareVar;
		QuestId = 0;
		IsTracking = false;
	}
}
