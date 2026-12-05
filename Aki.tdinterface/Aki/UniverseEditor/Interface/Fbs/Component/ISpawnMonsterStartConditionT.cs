namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterStartConditionT
{
	public ESpawnMonsterStartCondition Type { get; set; }

	public ISpawnMonsterStartConditionT()
	{
		Type = ESpawnMonsterStartCondition.Immediate;
	}
}
