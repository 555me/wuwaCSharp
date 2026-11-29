using System.Collections.Generic;

public class RacingBetsGroupRewardData
{
	public readonly int Id;

	private readonly List<RacingBetsRewardData> RewardDataList = new List<RacingBetsRewardData>();

	public RacingBetsGroupRewardData(int id)
	{
		Id = id;
	}

	public void AddRewardData(RacingBetsRewardData rewardData)
	{
		foreach (RacingBetsRewardData rewardData2 in RewardDataList)
		{
			if (rewardData2.Id == rewardData.Id)
			{
				return;
			}
		}
		RewardDataList.Add(rewardData);
	}

	public List<RacingBetsRewardData> GetRewardDataList()
	{
		List<RacingBetsRewardData> list = new List<RacingBetsRewardData>(RewardDataList);
		list.Sort((RacingBetsRewardData a, RacingBetsRewardData b) =>
		{
			int num = ((!a.CanReceiveReward()) ? 1 : 0);
			int num2 = ((!b.CanReceiveReward()) ? 1 : 0);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			int num3 = (a.IsTaskReceived() ? 1 : 0);
			int num4 = (b.IsTaskReceived() ? 1 : 0);
			return (num3 != num4) ? num3.CompareTo(num4) : a.Id.CompareTo(b.Id);
		});
		return list;
	}

	public bool CanReceiveRewards()
	{
		foreach (RacingBetsRewardData rewardData in RewardDataList)
		{
			if (rewardData.CanReceiveReward())
			{
				return true;
			}
		}
		return false;
	}
}
