public class TowerReward
{
	public bool? IsReceived = false;

	public int Target;

	public int RewardId;

	public int Index;

	public TowerReward(int target, int rewardId, int index)
	{
		Target = target;
		RewardId = rewardId;
		Index = index;
	}
}
