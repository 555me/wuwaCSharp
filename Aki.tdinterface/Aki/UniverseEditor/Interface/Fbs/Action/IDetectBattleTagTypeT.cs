namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDetectBattleTagTypeT
{
	public EDetectBattleTagType Type { get; set; }

	public IDetectBattleTagTypeT()
	{
		Type = EDetectBattleTagType.MonsterOnTheGround;
	}
}
