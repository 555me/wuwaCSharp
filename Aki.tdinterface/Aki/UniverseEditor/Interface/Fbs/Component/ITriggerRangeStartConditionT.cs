namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggerRangeStartConditionT
{
	public ESpawnMonsterStartCondition Type { get; set; }

	public int Range { get; set; }

	public ITriggerRangeStartConditionT()
	{
		Type = ESpawnMonsterStartCondition.Immediate;
		Range = 0;
	}
}
