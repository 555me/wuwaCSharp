namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDangoBrawlChallengeCompleteT
{
	public ECheckSystemStateType Type { get; set; }

	public int ChallengeId { get; set; }

	public ICheckDangoBrawlChallengeCompleteT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		ChallengeId = 0;
	}
}
