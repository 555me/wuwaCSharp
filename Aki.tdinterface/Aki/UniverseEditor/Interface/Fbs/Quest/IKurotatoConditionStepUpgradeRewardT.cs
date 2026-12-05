namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepUpgradeRewardT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepUpgradeRewardT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
