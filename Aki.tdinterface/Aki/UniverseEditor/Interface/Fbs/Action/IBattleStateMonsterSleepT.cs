namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBattleStateMonsterSleepT
{
	public ESetBattleTagType Type { get; set; }

	public IBattleStateMonsterSleepT()
	{
		Type = ESetBattleTagType.BattleMonsterLanding;
	}
}
