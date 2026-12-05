namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepBaseT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepBaseT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
