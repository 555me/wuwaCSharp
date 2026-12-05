namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckInCombatT
{
	public ECondition Type { get; set; }

	public bool InCombat { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckInCombatT()
	{
		Type = ECondition.CompareVar;
		InCombat = false;
		OnlinePlayerConditionTargetOption = null;
	}
}
