using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;

public class ActivityRoleTrialData : ActivityBaseData
{
	public List<RoleTrialTask> RoleTrialTaskList = new List<RoleTrialTask>();

	public readonly Dictionary<ChallengeState, ERoleTrialRewardState> StateResolver = new Dictionary<ChallengeState, ERoleTrialRewardState>
	{
		{
			(ChallengeState)0,
			ERoleTrialRewardState.InActive
		},
		{
			(ChallengeState)1,
			ERoleTrialRewardState.FinishedAndUnClaimed
		},
		{
			(ChallengeState)2,
			ERoleTrialRewardState.FinishedAndClaimed
		}
	};

	public List<int> RoleIdList = new List<int>();

	public List<int> RoleTrialIdList = new List<int>();

	public Dictionary<int, Tuple<double, double>> RoleBeginEndTimeMap = new Dictionary<int, Tuple<double, double>>();

	public readonly Dictionary<int, int> TrialToIdMap = new Dictionary<int, int>();

	private readonly Dictionary<int, ERoleTrialRewardState> RoleRewardStateMap = new Dictionary<int, ERoleTrialRewardState>();

	private readonly Dictionary<int, bool> RoleIsNewMap = new Dictionary<int, bool>();

	public int CurrentRoleId;

	private ERoleTrialFlowState RoleTrialState;

	public void SetRoleTrialState(ERoleTrialFlowState state)
	{
		RoleTrialState = state;
	}

	public bool IsRolePreviewOn()
	{
		return RoleTrialState == ERoleTrialFlowState.RolePreview;
	}

	public bool IsRoleInstanceOn()
	{
		return RoleTrialState == ERoleTrialFlowState.RoleInstance;
	}

	protected override void PhraseEx(ActivityData data)
	{
		if (CheckIfInShowTime() && !ActivityRoleTrialController.Instance.CurrentActivityIdList.Contains(data.Id))
		{
			ActivityRoleTrialController.Instance.CurrentActivityIdList.Add(data.Id);
		}
		RoleIdList.Clear();
		RoleTrialIdList.Clear();
		RoleTrialInfoActivity roleTrialInfoActivity = data.RoleTrialInfoActivity;
		if (roleTrialInfoActivity != null)
		{
			RoleTrialTaskList = new List<RoleTrialTask>((IEnumerable<RoleTrialTask>)roleTrialInfoActivity.RoleTrialTask);
			RefreshExData();
			RefreshIsNewMap();
			ActivityRoleTrialController.Instance.TryRefreshIsNewMap(this);
		}
	}

	public void RefreshExData()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		RoleIdList.Clear();
		RoleTrialIdList.Clear();
		double serverTime = TimeUtil.Instance.GetServerTime();
		foreach (RoleTrialTask roleTrialTask in RoleTrialTaskList)
		{
			ERoleTrialRewardState value = StateResolver[roleTrialTask.ChallengeState];
			Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(roleTrialTask.RoleId);
			Dictionary<int, int> trialToIdMap = TrialToIdMap;
			RoleTrialInfo value2 = roleTrialInfoConfigByRoleId.Value;
			trialToIdMap[value2.TrialRoleId] = roleTrialTask.RoleId;
			RoleRewardStateMap[roleTrialTask.RoleId] = value;
			long beginOpenTime = roleTrialTask.BeginOpenTime;
			if (beginOpenTime != 0L)
			{
				long endOpenTime = roleTrialTask.EndOpenTime;
				RoleBeginEndTimeMap[roleTrialTask.RoleId] = new Tuple<double, double>(beginOpenTime, endOpenTime);
				if (serverTime >= (double)beginOpenTime && serverTime < (double)endOpenTime)
				{
					RoleIdList.Add(roleTrialTask.RoleId);
					List<int> roleTrialIdList = RoleTrialIdList;
					value2 = roleTrialInfoConfigByRoleId.Value;
					roleTrialIdList.Add(value2.TrialRoleId);
				}
			}
			else
			{
				RoleIdList.Add(roleTrialTask.RoleId);
				List<int> roleTrialIdList2 = RoleTrialIdList;
				value2 = roleTrialInfoConfigByRoleId.Value;
				roleTrialIdList2.Add(value2.TrialRoleId);
			}
		}
	}

	public ERoleTrialRewardState GetRewardStateByRoleId(int roleId)
	{
		if (RoleRewardStateMap.TryGetValue(roleId, out var value))
		{
			return value;
		}
		return ERoleTrialRewardState.InActive;
	}

	public void SetRewardStateByRoleId(int roleId, ERoleTrialRewardState state)
	{
		RoleRewardStateMap[roleId] = state;
	}

	public int? GetInstanceIdByRoleId(int roleId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(roleId);
		if (!roleTrialInfoConfigByRoleId.HasValue)
		{
			return null;
		}
		RoleTrialInfo valueOrDefault = roleTrialInfoConfigByRoleId.GetValueOrDefault();
		return valueOrDefault.InstanceId;
	}

	public List<IItemGridData>? GetRewardDataByRoleId(int roleId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(roleId);
		if (roleTrialInfoConfigByRoleId.HasValue)
		{
			RoleTrialInfo value = roleTrialInfoConfigByRoleId.Value;
			if (value.RewardItemLength != 0)
			{
				ERoleTrialRewardState rewardStateByRoleId = GetRewardStateByRoleId(roleId);
				List<IItemGridData> list = new List<IItemGridData>();
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = roleTrialInfoConfigByRoleId.Value;
					if (num2 >= value.RewardItemLength)
					{
						break;
					}
					value = roleTrialInfoConfigByRoleId.Value;
					DicIntInt value2 = value.RewardItem(num).Value;
					int key = value2.Key;
					int value3 = value2.Value;
					TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value3);
					ItemGridData item2 = new ItemGridData
					{
						Item = item,
						HasClaimed = (rewardStateByRoleId == ERoleTrialRewardState.FinishedAndClaimed)
					};
					list.Add(item2);
					num++;
				}
				return list;
			}
		}
		return null;
	}

	public bool GetIsNewByRoleId(int roleId)
	{
		bool value;
		return RoleIsNewMap.TryGetValue(roleId, out value) & value;
	}

	public void RefreshIsNewMap()
	{
		Dictionary<int, Dictionary<int, double>> player = LocalStorage.GetPlayer<Dictionary<int, Dictionary<int, double>>>(ELocalStoragePlayerKey.RoleTrialRemindMap);
		foreach (RoleTrialTask roleTrialTask in RoleTrialTaskList)
		{
			int roleId = roleTrialTask.RoleId;
			if (!RoleBeginEndTimeMap.TryGetValue(roleId, out Tuple<double, double> value))
			{
				RoleIsNewMap[roleId] = false;
				continue;
			}
			double serverTime = TimeUtil.Instance.GetServerTime();
			if (serverTime < value.Item1 || serverTime >= value.Item2)
			{
				RoleIsNewMap[roleId] = false;
				continue;
			}
			double value2 = 0.0;
			if (player != null && player.TryGetValue(Id, out var value3))
			{
				value3.TryGetValue(roleId, out value2);
			}
			RoleIsNewMap[roleId] = value2 == 0.0 || !(value2 >= value.Item1);
		}
	}

	public Nullable GetConfigByRoleAndInstance(int roleInfoId, int instanceId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		foreach (int roleId in RoleIdList)
		{
			Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(roleId);
			if (!roleTrialInfoConfigByRoleId.HasValue)
			{
				continue;
			}
			RoleTrialInfo value = roleTrialInfoConfigByRoleId.Value;
			if (value.RoleId == roleInfoId)
			{
				value = roleTrialInfoConfigByRoleId.Value;
				if (value.InstanceId == instanceId)
				{
					return roleTrialInfoConfigByRoleId;
				}
			}
		}
		return null;
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		foreach (KeyValuePair<int, ERoleTrialRewardState> item in RoleRewardStateMap)
		{
			if (item.Value == ERoleTrialRewardState.FinishedAndUnClaimed && RoleIdList.Contains(item.Key))
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, bool> item2 in RoleIsNewMap)
		{
			if (item2.Value && RoleIdList.Contains(item2.Key))
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (RoleRewardStateMap.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, ERoleTrialRewardState> item in RoleRewardStateMap)
		{
			if (item.Value != ERoleTrialRewardState.FinishedAndClaimed)
			{
				return false;
			}
		}
		foreach (bool value in RoleIsNewMap.Values)
		{
			if (value)
			{
				return false;
			}
		}
		return true;
	}

	public void SaveRemindTime(int roleId)
	{
		Dictionary<int, Dictionary<int, double>> dictionary = LocalStorage.GetPlayer<Dictionary<int, Dictionary<int, double>>>(ELocalStoragePlayerKey.RoleTrialRemindMap);
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, Dictionary<int, double>>();
		}
		if (!dictionary.TryGetValue(Id, out var value))
		{
			value = new Dictionary<int, double>();
			dictionary[Id] = value;
		}
		value[roleId] = TimeUtil.Instance.GetServerTime();
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleTrialRemindMap, dictionary);
		RoleIsNewMap[roleId] = false;
	}
}
