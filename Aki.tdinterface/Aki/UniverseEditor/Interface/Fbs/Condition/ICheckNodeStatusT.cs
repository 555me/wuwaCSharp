namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckNodeStatusT
{
	public ECondition Type { get; set; }

	public int NodeId { get; set; }

	public ENodeStatusType Status { get; set; }

	public ICheckNodeStatusT()
	{
		Type = ECondition.CompareVar;
		NodeId = 0;
		Status = ENodeStatusType.NotActive;
	}
}
