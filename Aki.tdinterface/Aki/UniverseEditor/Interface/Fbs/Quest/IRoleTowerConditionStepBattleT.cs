namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerConditionStepBattleT
{
	public ERoleTowerConditionStep Type { get; set; }

	public IRoleTowerConditionStepBattleT()
	{
		Type = ERoleTowerConditionStep.Prepare;
	}
}
