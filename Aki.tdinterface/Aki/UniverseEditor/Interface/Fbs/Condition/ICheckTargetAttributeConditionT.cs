namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTargetAttributeConditionT
{
	public ECondition Type { get; set; }

	public IPlayerAttributeT Option { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckTargetAttributeConditionT()
	{
		Type = ECondition.CompareVar;
		Option = null;
		OnlinePlayerConditionTargetOption = null;
	}
}
