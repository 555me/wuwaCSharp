using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ItemReward;

public class GachaAccumulateData
{
	public int AccumulateId;

	public GachaAccumulateGroupData? GroupData;

	public bool HasClaimable
	{
		get
		{
			if (GroupData == null)
			{
				return false;
			}
			int cyclicBaseGachaNum = GetCyclicBaseGachaNum();
			foreach (GachaAccumulateRewardData rewardInfo in GroupData.RewardInfos)
			{
				if (rewardInfo.GetIfCyclic())
				{
					if (rewardInfo.GetCyclicPendingClaimCount(CurGachaNum, cyclicBaseGachaNum) > 0)
					{
						return true;
					}
				}
				else if (rewardInfo.Status == EGachaAccumulateRewardStatus.CanClaim)
				{
					return true;
				}
			}
			return false;
		}
	}

	public int CurGachaNum => GroupData?.CurGachaNum ?? 0;

	public List<int> CollectAllClaimableRewardIds()
	{
		List<int> list = new List<int>();
		if (GroupData == null)
		{
			return list;
		}
		int cyclicBaseGachaNum = GetCyclicBaseGachaNum();
		foreach (GachaAccumulateRewardData rewardInfo in GroupData.RewardInfos)
		{
			if (rewardInfo.GetIfResonantGift())
			{
				continue;
			}
			if (rewardInfo.GetIfCyclic())
			{
				if (rewardInfo.GetCyclicPendingClaimCount(CurGachaNum, cyclicBaseGachaNum) > 0)
				{
					list.Add(rewardInfo.Id);
				}
			}
			else if (rewardInfo.Status == EGachaAccumulateRewardStatus.CanClaim)
			{
				list.Add(rewardInfo.Id);
			}
		}
		return list;
	}

	public double GetCurrentGachaProgress()
	{
		GachaAccumulateGroupData? groupData = GroupData;
		int num = ((groupData != null && groupData.RewardInfos.Count > 0) ? GroupData.RewardInfos[GroupData.RewardInfos.Count - 1].GachaNum : 0);
		if (num == 0)
		{
			return 0.0;
		}
		return (double)CurGachaNum / (double)num;
	}

	public (int, int) GetProgress()
	{
		int num = 0;
		List<GachaAccumulateRewardData> list = GroupData?.RewardInfos ?? new List<GachaAccumulateRewardData>();
		int cyclicBaseGachaNum = GetCyclicBaseGachaNum();
		foreach (GachaAccumulateRewardData item in list)
		{
			if (item.GetIfCyclic())
			{
				num += item.GetCyclicPendingClaimCount(CurGachaNum, cyclicBaseGachaNum);
			}
			else if (item.Status != EGachaAccumulateRewardStatus.NotReached)
			{
				num++;
			}
		}
		return (num, list.Count);
	}

	public RewardItemData? GetTipsShowReward()
	{
		List<GachaAccumulateRewardData> list = GroupData?.RewardInfos ?? new List<GachaAccumulateRewardData>();
		foreach (GachaAccumulateRewardData item in list)
		{
			if (!item.GetIfCyclic() && item.Status == EGachaAccumulateRewardStatus.NotReached)
			{
				RewardItemData[] rewardItemList = item.GetRewardItemList();
				return (rewardItemList.Length != 0) ? rewardItemList[0] : null;
			}
		}
		GachaAccumulateRewardData gachaAccumulateRewardData = list.Find((GachaAccumulateRewardData r) => r.GetIfCyclic());
		bool flag = CurGachaNum >= GetCyclicBaseGachaNum();
		if (gachaAccumulateRewardData != null && (gachaAccumulateRewardData.IsPreView | flag))
		{
			RewardItemData[] rewardItemList2 = gachaAccumulateRewardData.GetRewardItemList();
			if (rewardItemList2.Length == 0)
			{
				return null;
			}
			return rewardItemList2[0];
		}
		List<GachaAccumulateRewardData> list2 = new List<GachaAccumulateRewardData>();
		foreach (GachaAccumulateRewardData item2 in list)
		{
			if (!item2.GetIfCyclic())
			{
				list2.Add(item2);
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		RewardItemData[] rewardItemList3 = list2[list2.Count - 1].GetRewardItemList();
		if (rewardItemList3.Length == 0)
		{
			return null;
		}
		return rewardItemList3[0];
	}

	public bool GetIfFinishAll()
	{
		foreach (GachaAccumulateRewardData item in GroupData?.RewardInfos ?? new List<GachaAccumulateRewardData>())
		{
			if (item.Status == EGachaAccumulateRewardStatus.NotReached)
			{
				return false;
			}
		}
		return true;
	}

	public int GetUnTakeRewardNum()
	{
		int num = 0;
		foreach (GachaAccumulateRewardData item in GroupData?.RewardInfos ?? new List<GachaAccumulateRewardData>())
		{
			if (item.Status == EGachaAccumulateRewardStatus.CanClaim)
			{
				num++;
			}
		}
		return num;
	}

	public bool GetIfTakeAllReward()
	{
		foreach (GachaAccumulateRewardData rewardInfo in GroupData.RewardInfos)
		{
			if (rewardInfo.Status != EGachaAccumulateRewardStatus.Claimed)
			{
				return false;
			}
		}
		return true;
	}

	public int GetNextRewardNeedGachaNum()
	{
		if (GroupData == null)
		{
			return 0;
		}
		foreach (GachaAccumulateRewardData rewardInfo in GroupData.RewardInfos)
		{
			if (!rewardInfo.GetIfCyclic() && rewardInfo.Status == EGachaAccumulateRewardStatus.NotReached)
			{
				return rewardInfo.GachaNum - CurGachaNum;
			}
		}
		int cyclicBaseGachaNum = GetCyclicBaseGachaNum();
		foreach (GachaAccumulateRewardData rewardInfo2 in GroupData.RewardInfos)
		{
			if (rewardInfo2.GetIfCyclic() && rewardInfo2.GachaNum > 0 && !IsCyclicAchievedFull(rewardInfo2))
			{
				int gachaNum = rewardInfo2.GachaNum;
				int num = (CurGachaNum - cyclicBaseGachaNum) % gachaNum;
				return (num == 0) ? gachaNum : (gachaNum - num);
			}
		}
		return 0;
	}

	public int GetCyclicBaseGachaNum()
	{
		int num = 0;
		foreach (GachaAccumulateRewardData item in GroupData?.RewardInfos ?? new List<GachaAccumulateRewardData>())
		{
			if (!item.GetIfCyclic() && item.GachaNum > num)
			{
				num = item.GachaNum;
			}
		}
		return num;
	}

	public bool IsCyclicExhausted(GachaAccumulateRewardData reward)
	{
		if (!reward.GetIfCyclic())
		{
			return false;
		}
		if (reward.CycleCount == -1)
		{
			return false;
		}
		return reward.CycleRewardedTimes >= reward.CycleCount;
	}

	public int GetCyclicAchievedTimes(GachaAccumulateRewardData reward)
	{
		if (!reward.GetIfCyclic() || reward.GachaNum <= 0)
		{
			return 0;
		}
		int cyclicBaseGachaNum = GetCyclicBaseGachaNum();
		if (CurGachaNum < cyclicBaseGachaNum)
		{
			return 0;
		}
		return (int)Math.Floor((double)(CurGachaNum - cyclicBaseGachaNum) / (double)reward.GachaNum);
	}

	public bool IsCyclicAchievedFull(GachaAccumulateRewardData reward)
	{
		if (!reward.GetIfCyclic() || reward.CycleCount == -1)
		{
			return false;
		}
		return GetCyclicAchievedTimes(reward) >= reward.CycleCount;
	}

	public bool GetIfAllRewardAchieved()
	{
		if (GroupData == null)
		{
			return false;
		}
		foreach (GachaAccumulateRewardData rewardInfo in GroupData.RewardInfos)
		{
			if (rewardInfo.GetIfCyclic())
			{
				if (rewardInfo.CycleCount == -1)
				{
					return false;
				}
				if (!IsCyclicAchievedFull(rewardInfo))
				{
					return false;
				}
			}
			else if (rewardInfo.Status == EGachaAccumulateRewardStatus.NotReached)
			{
				return false;
			}
		}
		return true;
	}

	public bool GetIfTakeAllRewardIncludingCyclic()
	{
		if (GroupData == null)
		{
			return false;
		}
		foreach (GachaAccumulateRewardData rewardInfo in GroupData.RewardInfos)
		{
			if (rewardInfo.GetIfCyclic())
			{
				if (rewardInfo.CycleCount == -1)
				{
					return false;
				}
				if (!IsCyclicExhausted(rewardInfo))
				{
					return false;
				}
			}
			else if (rewardInfo.Status != EGachaAccumulateRewardStatus.Claimed)
			{
				return false;
			}
		}
		return true;
	}
}
