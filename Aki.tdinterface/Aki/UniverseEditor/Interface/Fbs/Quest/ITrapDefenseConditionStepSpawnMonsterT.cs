namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseConditionStepSpawnMonsterT
{
	public ETrapDefenseConditionStep Type { get; set; }

	public ITrapDefenseConditionStepSpawnMonsterT()
	{
		Type = ETrapDefenseConditionStep.Reward;
	}
}
