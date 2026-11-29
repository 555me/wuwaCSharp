public class TimePointRewardData
{
	public int Id;

	public long RewardTime;

	public bool HasClaimed;

	public bool HasUnlock;

	public int CurrentCheckInCount;

	public int ConditionCount;

	public ETimePointRewardState RewardState
	{
		get
		{
			if (HasClaimed)
			{
				return ETimePointRewardState.UnlockAndClaimed;
			}
			if (HasUnlock)
			{
				return ETimePointRewardState.UnlockAndUnClaimed;
			}
			return ETimePointRewardState.Lock;
		}
	}
}
