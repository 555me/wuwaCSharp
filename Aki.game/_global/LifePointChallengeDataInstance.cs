using Aki.Protocol;

public class LifePointChallengeDataInstance
{
	private int Id;

	private bool HasGetReward;

	private long OpenTime;

	private int RewardId;

	private int EntityConfigId;

	private bool PreChallengeState;

	public int GetId()
	{
		return Id;
	}

	public bool GetHasGetReward()
	{
		return HasGetReward;
	}

	public long GetOpenTime()
	{
		return OpenTime / 1000;
	}

	public int GetRewardId()
	{
		return RewardId;
	}

	public int GetEntityConfigId()
	{
		return EntityConfigId;
	}

	public bool GetPreChallengeState()
	{
		return PreChallengeState;
	}

	public void Phrase(LifePointChallengeData data)
	{
		Id = data.ChallengeId;
		HasGetReward = data.Rewarded;
		OpenTime = data.OpenTime;
		RewardId = data.RewardId;
		EntityConfigId = data.EntityConfigId;
		PreChallengeState = data.PreChallenged;
	}
}
