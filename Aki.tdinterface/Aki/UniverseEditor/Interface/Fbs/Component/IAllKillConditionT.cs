namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAllKillConditionT
{
	public ESpawnMonsterCompleteCondition Type { get; set; }

	public IAllKillConditionT()
	{
		Type = ESpawnMonsterCompleteCondition.AllKill;
	}
}
