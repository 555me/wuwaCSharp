namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseConditionStepMapChangeT
{
	public ETrapDefenseConditionStep Type { get; set; }

	public ITrapDefenseConditionStepMapChangeT()
	{
		Type = ETrapDefenseConditionStep.Reward;
	}
}
