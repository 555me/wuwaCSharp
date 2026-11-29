namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBattleTagTypeT
{
	public ESetBattleTagType Type { get; set; }

	public ISetBattleTagTypeT()
	{
		Type = ESetBattleTagType.BattleMonsterLanding;
	}
}
