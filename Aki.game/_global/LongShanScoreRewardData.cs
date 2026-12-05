using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Reward;

public class LongShanScoreRewardData
{
	public int Id;

	public int Goal;

	public bool Achieved;

	public int DropId;

	private List<TItem> Rewards = new List<TItem>();

	public Func<int>? GetCurrentScore;

	public List<TItem> GetPreviewReward()
	{
		if (Rewards.Count == 0)
		{
			List<TItem> result = new List<TItem>();
			if (DropId == 0)
			{
				return result;
			}
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(DropId);
			Rewards = dropPackagePreviewItemList;
		}
		return Rewards;
	}

	public EActivityTaskState GetState()
	{
		if (Achieved)
		{
			return EActivityTaskState.FinishedAndClaimed;
		}
		if (GetCurrentScore == null)
		{
			return EActivityTaskState.Active;
		}
		if (GetCurrentScore() >= Goal)
		{
			return EActivityTaskState.FinishedAndUnclaimed;
		}
		return EActivityTaskState.Active;
	}
}
