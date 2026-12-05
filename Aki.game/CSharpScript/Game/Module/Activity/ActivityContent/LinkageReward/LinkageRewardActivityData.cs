using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

public class LinkageRewardActivityData : ActivityBaseData
{
	private readonly Dictionary<int, TimePointRewardData> NormalRewardDataMap = new Dictionary<int, TimePointRewardData>();

	private readonly Dictionary<int, TimePointRewardData> KeepRewardDataMap = new Dictionary<int, TimePointRewardData>();

	private int CurrentCheckInDay;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		NormalRewardDataMap.Clear();
		KeepRewardDataMap.Clear();
		LinkageCheckInActivityData linkageCheckInActivityData = data.LinkageCheckInActivityData;
		if (linkageCheckInActivityData == null)
		{
			return;
		}
		int num = (CurrentCheckInDay = linkageCheckInActivityData.CheckInDay);
		HashSet<int> hashSet = new HashSet<int>((IEnumerable<int>)linkageCheckInActivityData.NormalReward);
		HashSet<int> hashSet2 = new HashSet<int>((IEnumerable<int>)linkageCheckInActivityData.KeepReward);
		IReadOnlyList<LinkageReward> listByActivityId = LinkageRewardActivityConfig.Instance.GetListByActivityId(Id);
		if (listByActivityId == null || listByActivityId.Count == 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			return;
		}
		List<LinkageReward> list = new List<LinkageReward>(listByActivityId);
		list.Sort((LinkageReward a, LinkageReward b) => a.Id.CompareTo(b.Id));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			LinkageReward val = list[num2];
			int requiredCheckInDay = GetRequiredCheckInDay(num2);
			TimePointRewardData timePointRewardData = new TimePointRewardData
			{
				Id = val.Id,
				RewardTime = requiredCheckInDay,
				HasClaimed = hashSet.Contains(val.Id)
			};
			timePointRewardData.HasUnlock = !timePointRewardData.HasClaimed && num >= requiredCheckInDay;
			NormalRewardDataMap[val.Id] = timePointRewardData;
			if (val.KeepDropId > 0)
			{
				TimePointRewardData timePointRewardData2 = new TimePointRewardData
				{
					Id = val.Id,
					RewardTime = requiredCheckInDay,
					HasClaimed = hashSet2.Contains(val.Id)
				};
				timePointRewardData2.HasUnlock = !timePointRewardData2.HasClaimed && num >= requiredCheckInDay;
				KeepRewardDataMap[val.Id] = timePointRewardData2;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private static int GetRequiredCheckInDay(int sortedIndex)
	{
		return sortedIndex + 1;
	}

	public override bool GetExDataRedPointShowState()
	{
		return IsExitsRewardToGet();
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsAllRewardsClaimed();
	}

	private bool IsAllRewardsClaimed()
	{
		if (NormalRewardDataMap.Count <= 0)
		{
			return false;
		}
		foreach (TimePointRewardData value in NormalRewardDataMap.Values)
		{
			if (value.RewardState != ETimePointRewardState.UnlockAndClaimed)
			{
				return false;
			}
		}
		foreach (TimePointRewardData value2 in KeepRewardDataMap.Values)
		{
			if (value2.RewardState != ETimePointRewardState.UnlockAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsExitsRewardToGet()
	{
		foreach (TimePointRewardData value in NormalRewardDataMap.Values)
		{
			if (value.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				return true;
			}
		}
		foreach (TimePointRewardData value2 in KeepRewardDataMap.Values)
		{
			if (value2.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}

	public void SetRewardsToGotState(IReadOnlyList<int> ids, LinkageCheckInType linkageCheckInType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		bool flag = false;
		Dictionary<int, TimePointRewardData> dictionary = (((int)linkageCheckInType == 1) ? KeepRewardDataMap : NormalRewardDataMap);
		foreach (int id in ids)
		{
			if (dictionary.TryGetValue(id, out var value) && !value.HasClaimed)
			{
				value.HasClaimed = true;
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void RevertOptimisticClaimReward(IReadOnlyList<int> ids, LinkageCheckInType linkageCheckInType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		bool flag = false;
		Dictionary<int, TimePointRewardData> dictionary = (((int)linkageCheckInType == 1) ? KeepRewardDataMap : NormalRewardDataMap);
		foreach (int id in ids)
		{
			if (dictionary.TryGetValue(id, out var value) && value.HasClaimed)
			{
				value.HasClaimed = false;
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public int[] GetUnlockUnclaimedRewardIds(LinkageCheckInType linkageCheckInType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		Dictionary<int, TimePointRewardData> dictionary = (((int)linkageCheckInType == 1) ? KeepRewardDataMap : NormalRewardDataMap);
		List<int> list = new List<int>();
		foreach (TimePointRewardData value in dictionary.Values)
		{
			if (value.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				list.Add(value.Id);
			}
		}
		return list.ToArray();
	}

	public List<TimePointRewardData> GetRewardDataList()
	{
		List<TimePointRewardData> list = new List<TimePointRewardData>(NormalRewardDataMap.Values);
		list.Sort((TimePointRewardData a, TimePointRewardData b) => a.Id.CompareTo(b.Id));
		return list;
	}

	public List<TimePointRewardData> GetKeepRewardDataList()
	{
		List<TimePointRewardData> list = new List<TimePointRewardData>(KeepRewardDataMap.Values);
		list.Sort((TimePointRewardData a, TimePointRewardData b) => a.Id.CompareTo(b.Id));
		return list;
	}

	public int GetCurrentCheckInDay()
	{
		return CurrentCheckInDay;
	}
}
