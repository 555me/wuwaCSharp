namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseConditionStepRewardT
{
	public ETrapDefenseConditionStep Type { get; set; }

	public ITrapDefenseConditionStepRewardT()
	{
		Type = ETrapDefenseConditionStep.Reward;
	}
}
