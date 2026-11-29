namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseConditionStepBaseT
{
	public ETrapDefenseConditionStep Type { get; set; }

	public ITrapDefenseConditionStepBaseT()
	{
		Type = ETrapDefenseConditionStep.Reward;
	}
}
