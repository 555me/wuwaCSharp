namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepPrepareT
{
	public ERoleTowerConditionStep Type { get; set; }

	public IRoleTowerConditionStepPrepareT()
	{
		Type = ERoleTowerConditionStep.Prepare;
	}
}
