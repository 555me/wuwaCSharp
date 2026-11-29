namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepShoppingT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepShoppingT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
