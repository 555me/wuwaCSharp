namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareNpcPerformStateConditionT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public ECompare Compare { get; set; }

	public string State { get; set; }

	public ICompareNpcPerformStateConditionT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		Compare = ECompare.Eq;
		State = null;
	}
}
