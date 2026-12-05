namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepBaseT
{
	public ERoleTowerConditionStep Type { get; set; }

	public IRoleTowerConditionStepBaseT()
	{
		Type = ERoleTowerConditionStep.Prepare;
	}
}
