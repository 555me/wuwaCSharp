namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IHasBuffT
{
	public ECondition Type { get; set; }

	public long BuffId { get; set; }

	public ECompare Compare { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public IHasBuffT()
	{
		Type = ECondition.CompareVar;
		BuffId = 0L;
		Compare = ECompare.Eq;
		OnlinePlayerConditionTargetOption = null;
	}
}
