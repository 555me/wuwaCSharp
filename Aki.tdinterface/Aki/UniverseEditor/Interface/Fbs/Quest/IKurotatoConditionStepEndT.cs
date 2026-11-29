namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepEndT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepEndT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
