using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class GolemHackingActivityData : ActivityBaseData
{
	protected Dictionary<int, GolemHackingLevelGroupInfo> LevelGroup = new Dictionary<int, GolemHackingLevelGroupInfo>();

	protected Dictionary<int, List<int>> LevelUnlock = new Dictionary<int, List<int>>();

	protected Dictionary<int, GolemHackingLevelInfo> LevelInfo = new Dictionary<int, GolemHackingLevelInfo>();

	protected int? CurrentConfigId;

	protected override void OnInit(ActivityData data)
	{
		GolemCrackActivityInfo golemCrackActivityInfo = data.GolemCrackActivityInfo;
		if (golemCrackActivityInfo != null)
		{
			UpdateLevelInfo((IEnumerable<GolemCrackLevelInfo>)golemCrackActivityInfo.GolemCrackLevelInfos);
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		GolemCrackActivityInfo golemCrackActivityInfo = data.GolemCrackActivityInfo;
		if (golemCrackActivityInfo != null)
		{
			UpdateLevelInfo((IEnumerable<GolemCrackLevelInfo>)golemCrackActivityInfo.GolemCrackLevelInfos);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckRedDot();
	}

	protected override bool GetExDataFinishShowState()
	{
		var (num, num2) = GetGroupProgressState();
		return num == num2;
	}

	public int? GetCurrentId()
	{
		return CurrentConfigId;
	}

	public void SetCurrentId(int? currentId)
	{
		CurrentConfigId = currentId;
	}

	public void UpdateLevelInfo(IEnumerable<GolemCrackLevelInfo> levels)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		foreach (GolemCrackLevelInfo level in levels)
		{
			if (!LevelInfo.ContainsKey(level.Id))
			{
				GolemCrack value = ConfigGolemCrackById.GetConfig(level.Id, true).Value;
				GolemHackingLevelInfo value2 = new GolemHackingLevelInfo
				{
					LevelId = level.Id,
					UnlockTime = GetUnlockTime(level.UnlockTime),
					UnlockId = value.UnlockId,
					State = level.State
				};
				LevelInfo[level.Id] = value2;
				int num = value.Group;
				if (!LevelGroup.ContainsKey(num))
				{
					GolemHackingLevelGroupInfo value3 = new GolemHackingLevelGroupInfo
					{
						Group = num,
						LevelGroup = new List<int>()
					};
					LevelGroup[num] = value3;
				}
				LevelGroup[num].LevelGroup.Add(level.Id);
				if (value.UnlockId != level.Id)
				{
					if (!LevelUnlock.ContainsKey(value.UnlockId))
					{
						LevelUnlock[value.UnlockId] = new List<int>();
					}
					LevelUnlock[value.UnlockId].Add(level.Id);
				}
			}
			else
			{
				GolemHackingLevelInfo golemHackingLevelInfo = LevelInfo[level.Id];
				golemHackingLevelInfo.UnlockTime = GetUnlockTime(level.UnlockTime);
				golemHackingLevelInfo.State = level.State;
			}
		}
	}

	private long GetUnlockTime(long time)
	{
		return time;
	}

	public void OnLevelClear(int unlockLevelId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = LevelUnlock.TryGetValue(unlockLevelId, out List<int> value);
		LevelInfo[unlockLevelId].State = (GolemCrackState)2;
		if (!flag)
		{
			return;
		}
		foreach (int item in value)
		{
			GolemHackingLevelInfo golemHackingLevelInfo = LevelInfo[item];
			if ((int)golemHackingLevelInfo.State == 0 && (double)golemHackingLevelInfo.UnlockTime <= TimeUtil.Instance.GetServerTime())
			{
				golemHackingLevelInfo.State = (GolemCrackState)1;
			}
		}
	}

	public (int, int) GetGroupProgressState()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		bool flag = true;
		int num = 0;
		int num2 = 0;
		foreach (var (num4, golemHackingLevelGroupInfo2) in LevelGroup)
		{
			if (num4 == 7)
			{
				continue;
			}
			num2 += golemHackingLevelGroupInfo2.LevelGroup.Count;
			foreach (int item in golemHackingLevelGroupInfo2.LevelGroup)
			{
				GolemHackingLevelInfo golemHackingLevelInfo = LevelInfo[item];
				num += (((int)golemHackingLevelInfo.State == 2) ? 1 : 0);
				if ((int)golemHackingLevelInfo.State != 2)
				{
					flag = false;
				}
			}
		}
		if (((num2 > 0) & flag) && LevelGroup.TryGetValue(7, out GolemHackingLevelGroupInfo value))
		{
			num2 += value.LevelGroup.Count;
			foreach (int item2 in value.LevelGroup)
			{
				GolemHackingLevelInfo golemHackingLevelInfo2 = LevelInfo[item2];
				num += (((int)golemHackingLevelInfo2.State == 2) ? 1 : 0);
			}
		}
		return (num, num2);
	}

	public (EGolemHackingGroupState, int, int) GetGroupState(int id)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		int num = 0;
		int num2 = 0;
		GolemHackingLevelGroupInfo golemHackingLevelGroupInfo = LevelGroup[id];
		foreach (int item in golemHackingLevelGroupInfo.LevelGroup)
		{
			GolemHackingLevelInfo golemHackingLevelInfo = LevelInfo[item];
			num += (((int)golemHackingLevelInfo.State == 2) ? 1 : 0);
			num2 += (((int)golemHackingLevelInfo.State == 0) ? 1 : 0);
		}
		if (num == golemHackingLevelGroupInfo.LevelGroup.Count)
		{
			return (EGolemHackingGroupState.Clear, num, num);
		}
		if (num2 == golemHackingLevelGroupInfo.LevelGroup.Count)
		{
			return (EGolemHackingGroupState.Locked, num2, num2);
		}
		return (EGolemHackingGroupState.Normal, num, golemHackingLevelGroupInfo.LevelGroup.Count);
	}

	public List<GolemHackingLevelGroupInfo> GetLevelGroupList()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		List<GolemHackingLevelGroupInfo> list = new List<GolemHackingLevelGroupInfo>();
		bool flag = true;
		foreach (var (num2, golemHackingLevelGroupInfo2) in LevelGroup)
		{
			if (num2 == 7)
			{
				continue;
			}
			list.Add(golemHackingLevelGroupInfo2);
			foreach (int item in golemHackingLevelGroupInfo2.LevelGroup)
			{
				if ((int)LevelInfo[item].State != 2)
				{
					flag = false;
				}
			}
		}
		if (flag && LevelGroup.TryGetValue(7, out GolemHackingLevelGroupInfo value))
		{
			list.Add(value);
		}
		list.Sort((GolemHackingLevelGroupInfo a, GolemHackingLevelGroupInfo b) => a.Group - b.Group);
		return list;
	}

	public GolemHackingLevelGroupInfo GetGroupLevels(int groupId)
	{
		return LevelGroup[groupId];
	}

	public (bool, string) GetGroupLockTxt(int groupId)
	{
		int key = LevelGroup[groupId].LevelGroup[0];
		GolemHackingLevelInfo golemHackingLevelInfo = LevelInfo[key];
		if (TimeUtil.Instance.GetServerTime() >= (double)golemHackingLevelInfo.UnlockTime)
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("IntrusionProtocolActivity_Locked");
			return (false, configTextByKey);
		}
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("IntrusionProtocolActivity_NotOpened");
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(golemHackingLevelInfo.UnlockTime, configTextByKey2);
		return (true, remainTimeText);
	}

	public void GetGroupLockTips(int groupId)
	{
		int key = LevelGroup[groupId].LevelGroup[0];
		GolemHackingLevelInfo golemHackingLevelInfo = LevelInfo[key];
		if (TimeUtil.Instance.GetServerTime() >= (double)golemHackingLevelInfo.UnlockTime)
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("IntrusionProtocolActivity_LockedTips");
			ScrollingTipsController.Instance.ShowTipsByText(configTextByKey);
		}
		else
		{
			string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("IntrusionProtocolActivity_NotOpenedTips");
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(golemHackingLevelInfo.UnlockTime, configTextByKey2);
			ScrollingTipsController.Instance.ShowTipsByText(remainTimeText);
		}
	}

	public GolemHackingLevelInfo GetLevelInfo(int levelId)
	{
		return LevelInfo[levelId];
	}

	public bool CheckRedDot()
	{
		bool flag = IsBonusGroupUnlocked();
		foreach (var (num2, _) in LevelGroup)
		{
			if ((num2 != 7 || flag) && CheckGroupRedDot(num2))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsBonusGroupUnlocked()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		foreach (var (num2, golemHackingLevelGroupInfo2) in LevelGroup)
		{
			if (num2 == 7)
			{
				continue;
			}
			foreach (int item in golemHackingLevelGroupInfo2.LevelGroup)
			{
				if ((int)LevelInfo[item].State != 2)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckGroupRedDot(int groupId)
	{
		if (!LevelGroup.TryGetValue(groupId, out GolemHackingLevelGroupInfo value))
		{
			return false;
		}
		foreach (int item in value.LevelGroup)
		{
			if (CheckLevelRedDot(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckLevelRedDot(int levelId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (LevelInfo.TryGetValue(levelId, out GolemHackingLevelInfo value) && (int)value.State == 0)
		{
			return false;
		}
		Nullable config = ConfigGolemCrackById.GetConfig(levelId, true);
		if (!config.HasValue)
		{
			return false;
		}
		ServerStorageMap serverStorageMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)47) as ServerStorageMap;
		int num = 0;
		while (true)
		{
			int num2 = num;
			GolemCrack value2 = config.Value;
			if (num2 >= value2.ConfigIdsLength)
			{
				break;
			}
			value2 = config.Value;
			int key = value2.ConfigIds(num);
			if (serverStorageMap == null || serverStorageMap.Get(key).HasValue)
			{
				return false;
			}
			num++;
		}
		return true;
	}

	public void CheckIsUnlockWhenTimeUnlock(int groupId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in LevelGroup[groupId].LevelGroup)
		{
			foreach (var (key, list2) in LevelUnlock)
			{
				if (list2.Contains(item) && (int)LevelInfo[key].State == 2)
				{
					LevelInfo[item].State = (GolemCrackState)1;
				}
			}
		}
	}
}
