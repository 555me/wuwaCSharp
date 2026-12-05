namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepChestRewardT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepChestRewardT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
