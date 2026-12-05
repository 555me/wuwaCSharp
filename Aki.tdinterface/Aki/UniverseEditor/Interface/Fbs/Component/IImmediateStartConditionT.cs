namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IImmediateStartConditionT
{
	public ESpawnMonsterStartCondition Type { get; set; }

	public IImmediateStartConditionT()
	{
		Type = ESpawnMonsterStartCondition.Immediate;
	}
}
