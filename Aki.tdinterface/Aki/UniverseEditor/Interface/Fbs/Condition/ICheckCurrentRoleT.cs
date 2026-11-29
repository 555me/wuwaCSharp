namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCurrentRoleT
{
	public ECondition Type { get; set; }

	public int RoleId { get; set; }

	public ECompare Compare { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckCurrentRoleT()
	{
		Type = ECondition.CompareVar;
		RoleId = 0;
		Compare = ECompare.Eq;
		OnlinePlayerConditionTargetOption = null;
	}
}
