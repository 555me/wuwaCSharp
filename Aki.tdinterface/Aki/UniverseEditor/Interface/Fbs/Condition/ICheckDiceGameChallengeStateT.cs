namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDiceGameChallengeStateT
{
	public ECondition Type { get; set; }

	public int ChallengeId { get; set; }

	public EDiceGameChallengeStateType ChallengeState { get; set; }

	public ICheckDiceGameChallengeStateT()
	{
		Type = ECondition.CompareVar;
		ChallengeId = 0;
		ChallengeState = EDiceGameChallengeStateType.Default;
	}
}
