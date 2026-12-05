namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeConditionStepBaseT
{
	public ESurvivorsRougeConditionStep Type { get; set; }

	public ISurvivorsRougeConditionStepBaseT()
	{
		Type = ESurvivorsRougeConditionStep.Prepare;
	}
}
