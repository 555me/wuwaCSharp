namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBattleStateMonsterLandingT
{
	public ESetBattleTagType Type { get; set; }

	public IBattleStateMonsterLandingT()
	{
		Type = ESetBattleTagType.BattleMonsterLanding;
	}
}
