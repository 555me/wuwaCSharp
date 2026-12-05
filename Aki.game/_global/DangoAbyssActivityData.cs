using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class DangoAbyssActivityData : ActivityBaseData
{
	private bool InitDangoState;

	private readonly Dictionary<int, AbyssRewardInfo> RewardMap = new Dictionary<int, AbyssRewardInfo>();

	private readonly Dictionary<int, Dictionary<int, List<AbyssRewardInfo>>> RewardCategoryMap = new Dictionary<int, Dictionary<int, List<AbyssRewardInfo>>>();

	private readonly Dictionary<int, AbyssDangoRoleData> RoleMap = new Dictionary<int, AbyssDangoRoleData>();

	private readonly Dictionary<int, AbyssPluginItemInfo> PluginItemMap = new Dictionary<int, AbyssPluginItemInfo>();

	private readonly Dictionary<int, AbyssChallengeData> ChallengeDataMap = new Dictionary<int, AbyssChallengeData>();

	private int CurrentLikeCount;

	private long LimitStartTime;

	private long LimitEndTime;

	public override bool RedPointShowState
	{
		get
		{
			if (!CheckIfInShowTime())
			{
				return false;
			}
			if (IsUnLock() && DangoAbyssModel.Instance.GetAbyssDangoEnterNew())
			{
				return true;
			}
			return base.RedPointShowState;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		InitAllRoleData();
		AbyssInfo abyssInfo = data.AbyssInfo;
		foreach (AbyssPluginItemInfo pluginItem in abyssInfo.PluginItems)
		{
			UpdatePluginInfo(pluginItem);
		}
		foreach (AbyssRoleInfo role in abyssInfo.RoleList)
		{
			UpdateRoleInfo(role);
		}
		CurrentLikeCount = abyssInfo.LikeCount;
		PhraseChallengeData((IReadOnlyList<AbyssChallenge>)abyssInfo.ChallengeInfos);
		PhraseRewardInfo((IReadOnlyList<AbyssRewardInfo>)abyssInfo.RewardInfo);
		LimitStartTime = MathUtils.Instance.LongToBigInt(abyssInfo.LimitBeginTime) / 1000;
		LimitEndTime = MathUtils.Instance.LongToBigInt(abyssInfo.LimitEndTime) / 1000;
	}

	protected override bool GetExDataFinishShowState()
	{
		int[] rewardTypeTabList = GetRewardTypeTabList(2);
		foreach (int tab in rewardTypeTabList)
		{
			AbyssRewardInfo[] rewardInfoByRewardTypeAndTab = GetRewardInfoByRewardTypeAndTab(2, tab);
			for (int j = 0; j < rewardInfoByRewardTypeAndTab.Length; j++)
			{
				if (!rewardInfoByRewardTypeAndTab[j].GetHasGetReward())
				{
					return false;
				}
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		bool rewardTypeIfHaveCanTakeReward = GetRewardTypeIfHaveCanTakeReward(EAbyssShopType.Common);
		bool rewardTypeIfHaveCanTakeReward2 = GetRewardTypeIfHaveCanTakeReward(EAbyssShopType.Limit);
		bool dangoNewRedDot = DangoAbyssModel.Instance.GetDangoNewRedDot();
		if (GetPreGuideQuestFinishState())
		{
			return rewardTypeIfHaveCanTakeReward | rewardTypeIfHaveCanTakeReward2 | dangoNewRedDot;
		}
		return false;
	}

	public bool CheckInLimitTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)LimitStartTime)
		{
			return serverTime <= (double)LimitEndTime;
		}
		return false;
	}

	public string GetRemainTimeText()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = Math.Max((double)LimitEndTime - serverTime, 1.0);
		return TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText ?? "";
	}

	public bool EntranceRedDot()
	{
		return GetExDataRedPointShowState();
	}

	private void PhraseChallengeData(IReadOnlyList<AbyssChallenge> data)
	{
		foreach (AbyssChallenge datum in data)
		{
			if (ChallengeDataMap.TryGetValue(datum.ChallengeId, out AbyssChallengeData value))
			{
				value.Phrase(datum);
				continue;
			}
			AbyssChallengeData abyssChallengeData = new AbyssChallengeData();
			abyssChallengeData.Phrase(datum);
			ChallengeDataMap[abyssChallengeData.GetChallengeId()] = abyssChallengeData;
		}
	}

	private void PhraseRewardInfo(IReadOnlyList<AbyssRewardInfo> data)
	{
		foreach (AbyssRewardInfo datum in data)
		{
			if (!RewardMap.TryGetValue(datum.Id, out AbyssRewardInfo value))
			{
				value = new AbyssRewardInfo();
				value.Pharse(datum);
				RewardMap[datum.Id] = value;
			}
			else
			{
				value.Pharse(datum);
			}
			RefreshRewardCategoryMap(value);
		}
	}

	public AbyssRewardInfo? GetRewardInfoById(int id)
	{
		if (RewardMap.TryGetValue(id, out AbyssRewardInfo value))
		{
			return value;
		}
		return null;
	}

	public void OnRoleInfoUpdate(AbyssRoleInfoUpdateNotify notify)
	{
		foreach (AbyssRoleInfo role in notify.RoleList)
		{
			UpdateRoleInfo(role);
		}
	}

	public void OnAddRoleInfo(AbyssRoleAddNotify notify)
	{
		foreach (AbyssRoleInfo role in notify.RoleList)
		{
			UpdateRoleInfo(role, isAdd: true);
		}
	}

	public void OnPluginInfoUpdate(AbyssPluginItemInfoUpdateNotify notify)
	{
		foreach (AbyssPluginItemInfo pluginItem in notify.PluginItems)
		{
			UpdatePluginInfo(pluginItem);
		}
	}

	public void OnPluginAdd(AbyssPluginItemAddNotify notify)
	{
		foreach (AbyssPluginItemInfo pluginItem in notify.PluginItems)
		{
			UpdatePluginInfo(pluginItem);
		}
	}

	public void OnPluginEquip(AbyssRoleInfo data)
	{
		UpdateRoleInfo(data);
	}

	public void OnPluginRemove(AbyssPluginItemRemoveNotify notify)
	{
		foreach (int incrId in notify.IncrIds)
		{
			PluginItemMap.Remove(incrId);
		}
	}

	public void OnUpdateRewardIdList(AbyssRewardsUpdateNotify notify)
	{
		foreach (AbyssRewardInfo rewardInfo in notify.RewardInfos)
		{
			if (!RewardMap.TryGetValue(rewardInfo.Id, out AbyssRewardInfo value))
			{
				value = new AbyssRewardInfo();
				value.Pharse(rewardInfo);
				RewardMap[rewardInfo.Id] = value;
			}
			else
			{
				value.Pharse(rewardInfo);
			}
			RefreshRewardCategoryMap(value);
		}
	}

	public string GetRewardFinishProgressText()
	{
		int[] rewardTypeTabList = GetRewardTypeTabList(2);
		int num = 0;
		int num2 = 0;
		int[] array = rewardTypeTabList;
		foreach (int tab in array)
		{
			AbyssRewardInfo[] rewardInfoByRewardTypeAndTab = GetRewardInfoByRewardTypeAndTab(2, tab);
			foreach (AbyssRewardInfo abyssRewardInfo in rewardInfoByRewardTypeAndTab)
			{
				num2++;
				if (abyssRewardInfo.GetHasGetReward() || abyssRewardInfo.GetCanGetReward())
				{
					num++;
				}
			}
		}
		return StringUtils.Format("{0}/{1}", new string[2]
		{
			num.ToString(),
			num2.ToString()
		});
	}

	public bool GetRewardTypeIfHaveCanTakeReward(EAbyssShopType rewardType)
	{
		if (rewardType == EAbyssShopType.Limit && !CheckInLimitTime())
		{
			return false;
		}
		int[] rewardTypeTabList = GetRewardTypeTabList((int)rewardType);
		foreach (int tab in rewardTypeTabList)
		{
			AbyssRewardInfo[] rewardInfoByRewardTypeAndTab = GetRewardInfoByRewardTypeAndTab((int)rewardType, tab);
			foreach (AbyssRewardInfo abyssRewardInfo in rewardInfoByRewardTypeAndTab)
			{
				if (!abyssRewardInfo.GetHasGetReward() && abyssRewardInfo.GetCanGetReward())
				{
					return true;
				}
			}
		}
		return false;
	}

	public int[] GetRewardTypeTabList(int rewardType)
	{
		List<int> list = new List<int>();
		if (!RewardCategoryMap.TryGetValue(rewardType, out Dictionary<int, List<AbyssRewardInfo>> value))
		{
			return list.ToArray();
		}
		foreach (KeyValuePair<int, List<AbyssRewardInfo>> item in value)
		{
			list.Add(item.Key);
		}
		return list.ToArray();
	}

	public AbyssRewardInfo[] GetRewardInfoByRewardTypeAndTab(int rewardType, int tab)
	{
		if (!RewardCategoryMap.TryGetValue(rewardType, out Dictionary<int, List<AbyssRewardInfo>> value))
		{
			return Array.Empty<AbyssRewardInfo>();
		}
		if (!value.TryGetValue(tab, out var value2))
		{
			return Array.Empty<AbyssRewardInfo>();
		}
		return value2.ToArray();
	}

	public IActivityRewardData[] GetTaskActivityRewardDataList(int rewardType, int tab)
	{
		AbyssRewardInfo[] rewardInfoByRewardTypeAndTab = GetRewardInfoByRewardTypeAndTab(rewardType, tab);
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		AbyssRewardInfo[] array = rewardInfoByRewardTypeAndTab;
		for (int i = 0; i < array.Length; i++)
		{
			IActivityRewardData activityRewardData = array[i].GetActivityRewardData();
			list.Add(activityRewardData);
		}
		list.Sort(SortReward);
		return list.ToArray();
	}

	private int SortReward(IActivityRewardData a, IActivityRewardData b)
	{
		int rewardSort = GetRewardSort(b);
		int rewardSort2 = GetRewardSort(a);
		if (rewardSort == rewardSort2)
		{
			return a.Id.Value - b.Id.Value;
		}
		return rewardSort - rewardSort2;
	}

	private int GetRewardSort(IActivityRewardData data)
	{
		int num = 0;
		return data.RewardState switch
		{
			EActivityRewardState.Disabled => 2, 
			EActivityRewardState.Enable => 3, 
			EActivityRewardState.Claimed => 1, 
			_ => 4, 
		};
	}

	private void RefreshRewardCategoryMap(AbyssRewardInfo data)
	{
		if (!RewardCategoryMap.TryGetValue(data.GetRewardType(), out Dictionary<int, List<AbyssRewardInfo>> value))
		{
			value = new Dictionary<int, List<AbyssRewardInfo>>();
			RewardCategoryMap[data.GetRewardType()] = value;
		}
		int tabId = data.GetTabId();
		if (!value.TryGetValue(tabId, out var value2))
		{
			value2 = (value[tabId] = new List<AbyssRewardInfo>());
		}
		bool flag = false;
		for (int i = 0; i < value2.Count; i++)
		{
			if (value2[i].GetId() == data.GetId())
			{
				value2[i] = data;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			value2.Add(data);
		}
	}

	public void OnUpdateUnlockChallengeIdList(AbyssChallengeUpdateNotify notify)
	{
		PhraseChallengeData((IReadOnlyList<AbyssChallenge>)notify.ChallengeInfos);
	}

	public int[] GetUnLockChallengeIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			if (item.Value.GetIfUnlock())
			{
				list.Add(item.Value.GetChallengeId());
			}
		}
		return list.ToArray();
	}

	public int[] GetCanChallengeIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			if (item.Value.GetCanChallenge())
			{
				list.Add(item.Value.GetChallengeId());
			}
		}
		return list.ToArray();
	}

	public int GetLikeCount()
	{
		return CurrentLikeCount;
	}

	private void InitAllRoleData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!InitDangoState)
		{
			InitDangoState = true;
			AbyssActivity value = DangoAbyssConfig.Instance.GetAbyssActivityData(Id).Value;
			int[] array = value.DangoList();
			foreach (int id in array)
			{
				AbyssDangoRoleData abyssDangoRoleData = new AbyssDangoRoleData();
				AbyssLittleRole value2 = DangoAbyssConfig.Instance.GetDangoRoleById(id).Value;
				abyssDangoRoleData.Init(value2);
				RoleMap[value2.Id] = abyssDangoRoleData;
			}
		}
	}

	private void UpdateRoleInfo(AbyssRoleInfo data, bool isAdd = false)
	{
		UpdatePluginRoleInfo(data);
		if (!RoleMap.TryGetValue(data.Id, out AbyssDangoRoleData value))
		{
			value = new AbyssDangoRoleData();
			RoleMap[data.Id] = value;
		}
		if (isAdd)
		{
			DangoAbyssModel.Instance.SetDangoIfNew(data.Id, ifNew: true);
			DangoAbyssModel.Instance.SetDangoFormationIfNew(data.Id, ifNew: true);
		}
		RepeatedField<int> equipItems = data.EquipItems;
		List<int> list = new List<int>();
		foreach (int item in equipItems)
		{
			if (!PluginItemMap.TryGetValue(item, out AbyssPluginItemInfo value2) && item > 0)
			{
				Log.Instance.Error((ELogModule)199, (ELogAuthor)76, "团子中含有未初始化的插件", new ReadOnlySpan<(string, object)>(("dangoId", (object)data.Id)));
			}
			list.Add(value2?.GetConfigId() ?? 0);
		}
		value.Phrase(data, list.ToArray());
	}

	private void UpdatePluginRoleInfo(AbyssRoleInfo data)
	{
		if (!RoleMap.TryGetValue(data.Id, out AbyssDangoRoleData value))
		{
			return;
		}
		RepeatedField<int> equipItems = data.EquipItems;
		int[] equipItems2 = value.GetEquipItems();
		int count = equipItems.Count;
		for (int i = 0; i < count; i++)
		{
			int num = ((i < equipItems2.Length) ? equipItems2[i] : 0);
			int num2 = equipItems[i];
			if (num == num2)
			{
				continue;
			}
			if (num2 > 0 && PluginItemMap.TryGetValue(num2, out AbyssPluginItemInfo value2))
			{
				value2.SetRoleId(data.Id);
			}
			bool flag = false;
			foreach (int item in equipItems)
			{
				if (item == num)
				{
					flag = true;
					break;
				}
			}
			if (num > 0 && !flag && PluginItemMap.TryGetValue(num, out AbyssPluginItemInfo value3))
			{
				value3.SetRoleId(0);
			}
		}
	}

	public AbyssDangoRoleData? GetRoleDataById(int id)
	{
		if (RoleMap.TryGetValue(id, out AbyssDangoRoleData value))
		{
			return value;
		}
		return null;
	}

	public AbyssDangoRoleData[] GetAllDangoList()
	{
		List<AbyssDangoRoleData> list = new List<AbyssDangoRoleData>();
		foreach (KeyValuePair<int, AbyssDangoRoleData> item in RoleMap)
		{
			list.Add(item.Value);
		}
		return list.ToArray();
	}

	public string GetAbyssWorldProgressText()
	{
		int num = 0;
		foreach (KeyValuePair<int, AbyssDangoRoleData> item in RoleMap)
		{
			if (!item.Value.GetIfLock())
			{
				num++;
			}
		}
		return StringUtils.Format("{0}/{1}", new string[2]
		{
			num.ToString(),
			RoleMap.Count.ToString()
		});
	}

	public float GetAbyssWorldProgressPercentage()
	{
		int num = 0;
		foreach (KeyValuePair<int, AbyssDangoRoleData> item in RoleMap)
		{
			if (!item.Value.GetIfLock())
			{
				num++;
			}
		}
		return (float)num / (float)RoleMap.Count;
	}

	public string GetAbyssProgressText()
	{
		int num = GetCanChallengeIdList().Length;
		int count = ChallengeDataMap.Count;
		return StringUtils.Format("{0}/{1}", new string[2]
		{
			num.ToString(),
			count.ToString()
		});
	}

	public bool GetPreChallengeFinishState(int challengeId)
	{
		List<AbyssChallengeData> list = new List<AbyssChallengeData>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			list.Add(item.Value);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (list[i].GetChallengeId() == challengeId)
			{
				if (i == 0)
				{
					return true;
				}
				return list[i - 1].GetIfPass();
			}
		}
		return false;
	}

	public int GetCurrentLastFinishChallengeId()
	{
		int num = 0;
		List<AbyssChallengeData> list = new List<AbyssChallengeData>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			list.Add(item.Value);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (i == 0)
			{
				num = list[i].GetChallengeId();
			}
			else if (list[i - 1].GetIfPass())
			{
				num = list[i].GetChallengeId();
			}
		}
		if (num == 0)
		{
			num = GetFirstUnlockChallengeId();
		}
		return num;
	}

	public int GetCurrentCanSelectChallengeId()
	{
		int num = 0;
		List<AbyssChallengeData> list = new List<AbyssChallengeData>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			list.Add(item.Value);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (i == 0)
			{
				num = list[i].GetChallengeId();
				continue;
			}
			AbyssChallengeData abyssChallengeData = list[i - 1];
			AbyssChallengeData challengeData = list[i];
			if (abyssChallengeData.GetIfPass() && GetChallengeIfCanEnterState(challengeData))
			{
				num = list[i].GetChallengeId();
			}
		}
		if (num == 0)
		{
			num = GetFirstUnlockChallengeId();
		}
		return num;
	}

	private bool GetChallengeIfCanEnterState(AbyssChallengeData challengeData)
	{
		bool canChallenge = challengeData.GetCanChallenge();
		bool preChallengeFinishState = GetPreChallengeFinishState(challengeData.GetChallengeId());
		bool conditionFinishState = challengeData.GetConditionFinishState();
		bool overUnlockTime = challengeData.GetOverUnlockTime();
		return canChallenge & preChallengeFinishState & conditionFinishState & overUnlockTime;
	}

	public int GetFirstUnlockChallengeId()
	{
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			if (item.Value.GetIfUnlock())
			{
				return item.Value.GetChallengeId();
			}
		}
		return 0;
	}

	private void UpdatePluginInfo(AbyssPluginItemInfo data)
	{
		if (!PluginItemMap.TryGetValue(data.IncrId, out AbyssPluginItemInfo value))
		{
			value = new AbyssPluginItemInfo(data);
			PluginItemMap[data.IncrId] = value;
		}
	}

	public AbyssPluginItemInfo? GetPluginItemInfoById(int incId)
	{
		if (PluginItemMap.TryGetValue(incId, out AbyssPluginItemInfo value))
		{
			return value;
		}
		return null;
	}

	public AbyssPluginItemInfo[] GetPluginItemInfoAll()
	{
		List<AbyssPluginItemInfo> list = new List<AbyssPluginItemInfo>();
		foreach (KeyValuePair<int, AbyssPluginItemInfo> item in PluginItemMap)
		{
			list.Add(item.Value);
		}
		return list.ToArray();
	}

	public AbyssChallengeData[] GetAbyssChallengeDataList()
	{
		List<AbyssChallengeData> list = new List<AbyssChallengeData>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			list.Add(item.Value);
		}
		return list.ToArray();
	}

	public AbyssChallengeData[] GetAbyssChallengeRankList()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		List<AbyssChallengeData> list = new List<AbyssChallengeData>();
		foreach (KeyValuePair<int, AbyssChallengeData> item in ChallengeDataMap)
		{
			list.Add(item.Value);
		}
		List<AbyssChallengeData> list2 = new List<AbyssChallengeData>();
		foreach (AbyssChallengeData item2 in list)
		{
			int challengeId = item2.GetChallengeId();
			Nullable dangoAbyssInstById = DangoAbyssConfig.Instance.GetDangoAbyssInstById(challengeId);
			if (dangoAbyssInstById.HasValue)
			{
				AbyssInst value = dangoAbyssInstById.Value;
				if (value.RankOpen)
				{
					list2.Add(item2);
				}
			}
		}
		return list2.ToArray();
	}

	public AbyssChallengeData? GetAbyssChallengeDataById(int id)
	{
		if (ChallengeDataMap.TryGetValue(id, out AbyssChallengeData value))
		{
			return value;
		}
		return null;
	}
}
