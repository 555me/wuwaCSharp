namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepLoadSubLevelT
{
	public ERoleTowerConditionStep Type { get; set; }

	public IRoleTowerConditionStepLoadSubLevelT()
	{
		Type = ERoleTowerConditionStep.Prepare;
	}
}
