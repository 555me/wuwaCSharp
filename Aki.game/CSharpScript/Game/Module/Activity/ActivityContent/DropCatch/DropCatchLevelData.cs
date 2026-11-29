using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchLevelData
{
	public int ConfigId;

	public double UnlockTime;

	public int HighestScore;

	public List<EDropCatchLevelState> RewardStates = new List<EDropCatchLevelState>();

	public bool IsUnlock => UnlockTime <= TimeUtil.Instance.GetServerTime();

	public bool IsAllRewarded
	{
		get
		{
			if (RewardStates == null || RewardStates.Count == 0)
			{
				return false;
			}
			foreach (EDropCatchLevelState rewardState in RewardStates)
			{
				if (rewardState != EDropCatchLevelState.Rewarded)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IsAllStar
	{
		get
		{
			if (RewardStates == null || RewardStates.Count == 0)
			{
				return false;
			}
			foreach (EDropCatchLevelState rewardState in RewardStates)
			{
				if (rewardState == EDropCatchLevelState.Lock)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool HasAnyStar
	{
		get
		{
			if (RewardStates == null || RewardStates.Count == 0)
			{
				return false;
			}
			foreach (EDropCatchLevelState rewardState in RewardStates)
			{
				if (rewardState == EDropCatchLevelState.Unlock || rewardState == EDropCatchLevelState.Rewarded)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool CanReceiveReward
	{
		get
		{
			if (RewardStates == null || RewardStates.Count == 0)
			{
				return false;
			}
			foreach (EDropCatchLevelState rewardState in RewardStates)
			{
				if (rewardState == EDropCatchLevelState.Unlock)
				{
					return true;
				}
			}
			return false;
		}
	}

	public EDropCatchLevelState? GetTargetStarState(int starIndex)
	{
		if (RewardStates == null || RewardStates.Count == 0)
		{
			return EDropCatchLevelState.Lock;
		}
		return RewardStates[starIndex];
	}
}
