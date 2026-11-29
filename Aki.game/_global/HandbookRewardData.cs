using System.Collections.Generic;
using CSharpScript.Game.Module.Reward;

public class HandbookRewardData
{
	public int Id;

	public int Goal;

	public bool Achieved;

	public int DropId;

	private List<TItem> Rewards = new List<TItem>();

	public List<TItem> GetPreviewReward()
	{
		if (Rewards.Count == 0)
		{
			if (DropId == 0)
			{
				return new List<TItem>();
			}
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(DropId);
			if (dropPackagePreviewItemList != null)
			{
				Rewards = dropPackagePreviewItemList;
			}
			return Rewards;
		}
		return Rewards;
	}

	public EHandbookRewardState GetState(int currentGoal)
	{
		if (Achieved)
		{
			return EHandbookRewardState.FinishedAndClaimed;
		}
		if (currentGoal >= Goal)
		{
			return EHandbookRewardState.FinishedAndUnclaimed;
		}
		return EHandbookRewardState.Active;
	}
}
