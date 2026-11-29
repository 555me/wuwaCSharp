namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseConditionStepPreviewT
{
	public ETrapDefenseConditionStep Type { get; set; }

	public ITrapDefenseConditionStepPreviewT()
	{
		Type = ETrapDefenseConditionStep.Reward;
	}
}
