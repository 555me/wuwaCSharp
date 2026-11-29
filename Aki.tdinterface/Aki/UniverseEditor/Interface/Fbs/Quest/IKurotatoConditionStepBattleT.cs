namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoConditionStepBattleT
{
	public EKurotatoConditionStep Type { get; set; }

	public IKurotatoConditionStepBattleT()
	{
		Type = EKurotatoConditionStep.Prepare;
	}
}
