namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeConditionStepChooseWeaponT
{
	public ESurvivorsRougeConditionStep Type { get; set; }

	public ISurvivorsRougeConditionStepChooseWeaponT()
	{
		Type = ESurvivorsRougeConditionStep.Prepare;
	}
}
