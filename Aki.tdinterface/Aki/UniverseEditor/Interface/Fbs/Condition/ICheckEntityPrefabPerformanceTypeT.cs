namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityPrefabPerformanceTypeT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public string PerformanceTag { get; set; }

	public ECompare Compare { get; set; }

	public ICheckEntityPrefabPerformanceTypeT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		PerformanceTag = null;
		Compare = ECompare.Eq;
	}
}
