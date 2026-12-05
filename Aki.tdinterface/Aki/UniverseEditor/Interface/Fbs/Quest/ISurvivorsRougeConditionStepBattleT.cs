namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeConditionStepBattleT
{
	public ESurvivorsRougeConditionStep Type { get; set; }

	public ISurvivorsRougeConditionStepBattleT()
	{
		Type = ESurvivorsRougeConditionStep.Prepare;
	}
}
