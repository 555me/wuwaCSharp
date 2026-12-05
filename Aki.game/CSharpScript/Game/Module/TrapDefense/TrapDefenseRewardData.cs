using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRewardData
{
	private int ActivityId;

	public Dictionary<ETrapDefenseRewardType, List<TrapDefenseRewardItemData>> RewardTypeMap = new Dictionary<ETrapDefenseRewardType, List<TrapDefenseRewardItemData>>();

	public TrapDefenseSpecialRewardData? SpecialRewardData;

	public Dictionary<int, TrapDefenseRewardItemData> RewardDataMap = new Dictionary<int, TrapDefenseRewardItemData>();

	public List<TrapDefenseRewardItemData> FixedRewardDataList = new List<TrapDefenseRewardItemData>();

	public long LimitBeginTime;

	public long LimitEndTime;

	public static TrapDefenseRewardData Create(int activityId)
	{
		TrapDefenseRewardData trapDefenseRewardData = new TrapDefenseRewardData();
		trapDefenseRewardData.ActivityId = activityId;
		trapDefenseRewardData.Init();
		return trapDefenseRewardData;
	}

	public void UpdateRewardsByServerData(TrapDefenseRewardInfo[] serverDataList)
	{
		foreach (TrapDefenseRewardInfo val in serverDataList)
		{
			ConditionTask taskInfo = val.TaskInfo;
			int key = ((taskInfo != null) ? taskInfo.Id : 0);
			if (RewardDataMap.TryGetValue(key, out TrapDefenseRewardItemData value))
			{
				value.UpdateByServerData(val);
			}
		}
	}

	public void SetLimitTime(long beginTime, long endTime)
	{
		LimitBeginTime = beginTime;
		LimitEndTime = endTime;
	}

	public void SetLimitTime(int beginTime, int endTime)
	{
		LimitBeginTime = beginTime;
		LimitEndTime = endTime;
	}

	public List<TrapDefenseRewardItemData> GetRewardListByType(ETrapDefenseRewardType type)
	{
		if (RewardTypeMap.TryGetValue(type, out List<TrapDefenseRewardItemData> value))
		{
			value.Sort(RewardListSortFunc);
			return value;
		}
		return new List<TrapDefenseRewardItemData>();
	}

	public (int, int) GetRewardProgressByType(ETrapDefenseRewardType type)
	{
		List<TrapDefenseRewardItemData> rewardListByType = GetRewardListByType(type);
		int num = 0;
		foreach (TrapDefenseRewardItemData item in rewardListByType)
		{
			if (item.State == ETrapDefenseRewardState.Claimed)
			{
				num++;
			}
		}
		return (num, rewardListByType.Count);
	}

	public (int, int) GetLimitRewardTotalProgress()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 1; i < 5; i++)
		{
			ETrapDefenseRewardType type = (ETrapDefenseRewardType)i;
			(int, int) rewardProgressByType = GetRewardProgressByType(type);
			int item = rewardProgressByType.Item1;
			int item2 = rewardProgressByType.Item2;
			num += item;
			num2 += item2;
		}
		num2++;
		int num3 = num;
		TrapDefenseSpecialRewardData? specialRewardData = SpecialRewardData;
		num = num3 + ((specialRewardData != null && specialRewardData.State == ETrapDefenseRewardState.Claimed) ? 1 : 0);
		return (num, num2);
	}

	public string GetLimitRewardRemainTimeStr()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3((double)LimitEndTime * TimeUtil.Instance.Millisecond - serverTime);
		return ((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? "";
	}

	public bool IsOpenLimitReward()
	{
		double startTime = (double)LimitBeginTime * TimeUtil.Instance.Millisecond;
		double endTime = (double)LimitEndTime * TimeUtil.Instance.Millisecond;
		return TimeUtil.Instance.IsInTimeSpan(startTime, endTime);
	}

	public void RequestClaimRewardByType(ETrapDefenseRewardType type)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (TrapDefenseRewardItemData item in GetRewardListByType(type))
		{
			if (item.State == ETrapDefenseRewardState.CanClaim)
			{
				list.Add(item.Id);
			}
		}
		TrapDefenseController.Instance.RequestTrapDefenseRewardClaim(list);
	}

	public void RequestFixedReward()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (TrapDefenseRewardItemData fixedRewardData in FixedRewardDataList)
		{
			if (fixedRewardData.State == ETrapDefenseRewardState.CanClaim)
			{
				list.Add(fixedRewardData.Id);
			}
		}
		TrapDefenseController.Instance.RequestTrapDefenseRewardClaim(list);
	}

	private void Init()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		foreach (TrapDefenseReward item in TrapDefenseConfig.Instance?.GetRewardListByActivityId(ActivityId) ?? Array.Empty<TrapDefenseReward>())
		{
			TrapDefenseReward current = item;
			ETrapDefenseRewardType type = (ETrapDefenseRewardType)current.Type;
			if (!RewardTypeMap.ContainsKey(type))
			{
				RewardTypeMap.Add(type, new List<TrapDefenseRewardItemData>());
			}
			TrapDefenseRewardItemData trapDefenseRewardItemData = TrapDefenseRewardItemData.Create(current);
			if (!current.IsPermanent)
			{
				RewardTypeMap[type].Add(trapDefenseRewardItemData);
			}
			RewardDataMap.Add(trapDefenseRewardItemData.Id, trapDefenseRewardItemData);
			if (current.IsPermanent)
			{
				FixedRewardDataList.Add(trapDefenseRewardItemData);
			}
		}
		foreach (List<TrapDefenseRewardItemData> value in RewardTypeMap.Values)
		{
			value.Sort(RewardListSortFunc);
		}
		IReadOnlyList<TrapDefenseSpecialReward> readOnlyList = TrapDefenseConfig.Instance?.GetSpecialRewardByActivityId(ActivityId);
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			SpecialRewardData = TrapDefenseSpecialRewardData.Create(readOnlyList[0]);
		}
	}

	private int RewardListSortFunc(TrapDefenseRewardItemData a, TrapDefenseRewardItemData b)
	{
		if (a.State != b.State)
		{
			if (a.State >= b.State)
			{
				return -1;
			}
			return 1;
		}
		if (a.Id <= b.Id)
		{
			return -1;
		}
		return 1;
	}

	public void SortFixedRewardList()
	{
		FixedRewardDataList.Sort(RewardListSortFunc);
	}

	public (int, int) GetFixedRewardTotalProgress()
	{
		int num = 0;
		foreach (TrapDefenseRewardItemData fixedRewardData in FixedRewardDataList)
		{
			if (fixedRewardData.State == ETrapDefenseRewardState.Claimed)
			{
				num++;
			}
		}
		int count = FixedRewardDataList.Count;
		return (num, count);
	}

	public bool IsCanClaimLimitReward()
	{
		foreach (List<TrapDefenseRewardItemData> value in RewardTypeMap.Values)
		{
			foreach (TrapDefenseRewardItemData item in value)
			{
				if (item.State == ETrapDefenseRewardState.CanClaim)
				{
					return true;
				}
			}
		}
		TrapDefenseSpecialRewardData? specialRewardData = SpecialRewardData;
		if (specialRewardData == null)
		{
			return false;
		}
		return specialRewardData.State == ETrapDefenseRewardState.CanClaim;
	}

	public bool IsCanClaimLimitRewardByType(ETrapDefenseRewardType type)
	{
		foreach (TrapDefenseRewardItemData item in GetRewardListByType(type))
		{
			if (item.State == ETrapDefenseRewardState.CanClaim)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsCanClaimFixedReward()
	{
		foreach (TrapDefenseRewardItemData fixedRewardData in FixedRewardDataList)
		{
			if (fixedRewardData.State == ETrapDefenseRewardState.CanClaim)
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotFixedReward()
	{
		return IsCanClaimFixedReward();
	}

	public bool RedDotLimitReward()
	{
		return IsCanClaimLimitReward();
	}

	public bool IsAllRewardClaimed()
	{
		TrapDefenseSpecialRewardData? specialRewardData = SpecialRewardData;
		if (specialRewardData == null || specialRewardData.State != ETrapDefenseRewardState.Claimed)
		{
			return false;
		}
		foreach (TrapDefenseRewardItemData fixedRewardData in FixedRewardDataList)
		{
			if (fixedRewardData.State != ETrapDefenseRewardState.Claimed)
			{
				return false;
			}
		}
		foreach (List<TrapDefenseRewardItemData> value in RewardTypeMap.Values)
		{
			foreach (TrapDefenseRewardItemData item in value)
			{
				if (item.State != ETrapDefenseRewardState.Claimed)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsFixedRewardAllClaimed()
	{
		foreach (TrapDefenseRewardItemData fixedRewardData in FixedRewardDataList)
		{
			if (fixedRewardData.State != ETrapDefenseRewardState.Claimed)
			{
				return false;
			}
		}
		return true;
	}
}
