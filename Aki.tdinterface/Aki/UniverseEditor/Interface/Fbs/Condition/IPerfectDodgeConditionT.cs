namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPerfectDodgeConditionT
{
	public EBattleConditionType Type { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public IPerfectDodgeConditionT()
	{
		Type = EBattleConditionType.BattleTag;
		OnlinePlayerConditionTargetOption = null;
	}
}
