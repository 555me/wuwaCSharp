namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepSettleT
{
	public ERoleTowerConditionStep Type { get; set; }

	public IRoleTowerConditionStepSettleT()
	{
		Type = ERoleTowerConditionStep.Prepare;
	}
}
