namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepUpdateBatchT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepUpdateBatchT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
