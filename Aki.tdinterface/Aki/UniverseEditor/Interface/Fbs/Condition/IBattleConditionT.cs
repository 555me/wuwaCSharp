namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IBattleConditionT
{
	public EBattleConditionType Type { get; set; }

	public IBattleConditionT()
	{
		Type = EBattleConditionType.BattleTag;
	}
}
