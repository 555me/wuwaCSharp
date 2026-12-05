public class DailyActivityRewardData
{
	public int MaxIndex;

	public double Progress;

	public int RewardId;

	public DailyActivityRewardData(int rewardId, double progress, int maxIndex)
	{
		RewardId = rewardId;
		Progress = progress;
		MaxIndex = maxIndex;
	}
}
