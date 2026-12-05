namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepSaveRoleT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepSaveRoleT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
