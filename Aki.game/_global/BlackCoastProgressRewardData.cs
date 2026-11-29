using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Reward;

public class BlackCoastProgressRewardData
{
	public int Id;

	public int Goal;

	public bool Achieved;

	public int DropId;

	private List<TItem> Rewards = new List<TItem>();

	public Func<int>? GetCurrentGoal;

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
		if (GetCurrentGoal == null)
		{
			return EActivityTaskState.Active;
		}
		if (GetCurrentGoal() >= Goal)
		{
			return EActivityTaskState.FinishedAndUnclaimed;
		}
		return EActivityTaskState.Active;
	}
}
