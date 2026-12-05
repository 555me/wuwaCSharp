namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKuroSimpleCombatKillMonsterSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public IKuroSimpleCombatKillMonsterSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
	}
}
