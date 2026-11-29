namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckBvbChallengeStateT
{
	public ECondition Type { get; set; }

	public int ChallengeId { get; set; }

	public EBvbChallengeStateType ChallengeState { get; set; }

	public ICheckBvbChallengeStateT()
	{
		Type = ECondition.CompareVar;
		ChallengeId = 0;
		ChallengeState = EBvbChallengeStateType.Default;
	}
}
