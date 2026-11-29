namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDetectBattleMonsterOnGroundT
{
	public EDetectBattleTagType Type { get; set; }

	public IDetectBattleMonsterOnGroundT()
	{
		Type = EDetectBattleTagType.MonsterOnTheGround;
	}
}
