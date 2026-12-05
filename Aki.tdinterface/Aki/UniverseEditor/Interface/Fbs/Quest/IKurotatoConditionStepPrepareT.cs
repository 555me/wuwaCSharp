namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepPrepareT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepPrepareT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
