namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICounterAttackConditionT
{
	public EBattleConditionType Type { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICounterAttackConditionT()
	{
		Type = EBattleConditionType.BattleTag;
		OnlinePlayerConditionTargetOption = null;
	}
}
