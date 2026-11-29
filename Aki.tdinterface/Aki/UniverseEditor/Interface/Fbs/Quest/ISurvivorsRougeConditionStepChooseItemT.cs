namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeConditionStepChooseItemT
{
	public ESurvivorsRougeConditionStep Type { get; set; }

	public ISurvivorsRougeConditionStepChooseItemT()
	{
		Type = ESurvivorsRougeConditionStep.Prepare;
	}
}
