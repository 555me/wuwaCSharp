namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlipperConditionStepFightT
{
	public EFlipperConditionStep Type { get; set; }

	public IFlipperConditionStepFightT()
	{
		Type = EFlipperConditionStep.Fight;
	}
}
