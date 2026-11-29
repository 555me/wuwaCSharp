namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeConditionStepEndT
{
	public ESurvivorsRougeConditionStep Type { get; set; }

	public ISurvivorsRougeConditionStepEndT()
	{
		Type = ESurvivorsRougeConditionStep.Prepare;
	}
}
