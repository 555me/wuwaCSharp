namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckChildQuestStatusT
{
	public ECondition Type { get; set; }

	public int NodeId { get; set; }

	public EQuestNodeStatusType Status { get; set; }

	public ICheckChildQuestStatusT()
	{
		Type = ECondition.CompareVar;
		NodeId = 0;
		Status = EQuestNodeStatusType.CqnsNotActive;
	}
}
