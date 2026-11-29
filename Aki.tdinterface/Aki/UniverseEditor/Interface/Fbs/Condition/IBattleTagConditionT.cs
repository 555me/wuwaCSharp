namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IBattleTagConditionT
{
	public EBattleConditionType Type { get; set; }

	public int EntityId { get; set; }

	public int TagConfigId { get; set; }

	public IBattleTagConditionT()
	{
		Type = EBattleConditionType.BattleTag;
		EntityId = 0;
		TagConfigId = 0;
	}
}
