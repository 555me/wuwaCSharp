namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterCompleteConditionT
{
	public ESpawnMonsterCompleteCondition Type { get; set; }

	public ISpawnMonsterCompleteConditionT()
	{
		Type = ESpawnMonsterCompleteCondition.AllKill;
	}
}
