using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossChallengeData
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

	public void Phrase(LineCrossChallengeData data)
	{
		Id = data.ChallengeId;
		HasGetReward = data.Rewarded;
		OpenTime = data.OpenTime;
		RewardId = data.RewardId;
		EntityConfigId = data.EntityConfigId;
		PreChallengeState = data.PreChallenged;
	}
}
