namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlipperConditionStepBaseT
{
	public EFlipperConditionStep Type { get; set; }

	public IFlipperConditionStepBaseT()
	{
		Type = EFlipperConditionStep.Fight;
	}
}
