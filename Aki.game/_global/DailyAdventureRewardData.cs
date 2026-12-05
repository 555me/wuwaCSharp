public class DailyAdventureRewardData
{
	public int RewardId;

	public int Point;

	public ERewardState RewardState = ERewardState.Progress;

	public void RefreshState(bool hasTaken, int? currentPoint = null)
	{
		if (hasTaken)
		{
			RewardState = ERewardState.FinishedAndClaimed;
		}
		else if (currentPoint.HasValue)
		{
			RewardState = ((!(currentPoint >= Point)) ? ERewardState.Progress : ERewardState.FinishedAndUnClaimed);
		}
	}
}
