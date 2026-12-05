namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepTeamUpgradeT
{
	public ERoleTowerConditionStep Type { get; set; }

	public IRoleTowerConditionStepTeamUpgradeT()
	{
		Type = ERoleTowerConditionStep.Prepare;
	}
}
