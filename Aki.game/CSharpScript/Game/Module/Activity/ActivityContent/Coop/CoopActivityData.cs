using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopActivityData : ActivityBaseData
{
	public Dictionary<int, CoopRoleData> CoopRoleDataDict = new Dictionary<int, CoopRoleData>();

	public Dictionary<int, CoopLevelData> CoopLevelDataDict = new Dictionary<int, CoopLevelData>();

	public HashSet<int> CoopSpRewardClaimedSet = new HashSet<int>();

	public List<CoopSpRewardData> CoopSpRewardDataList = new List<CoopSpRewardData>();

	public HashSet<int> PreCompleteLevelIdSet = new HashSet<int>();

	public List<CoopRoleData> CoopRoleDataList => new List<CoopRoleData>(CoopRoleDataDict.Values);

	protected override void PhraseEx(ActivityData data)
	{
		InitCoopRoleItemDataList((IList<CoopRoleInfo>)data.RoleCoopActivityData.CoopRoleInfos);
		InitCoopLevelItemDataList((IList<CoopTaskCompleteInfo>)data.RoleCoopActivityData.CoopTaskCompleteInfos);
		InitCoopSpRewardDataList((IList<int>)data.RoleCoopActivityData.RewardGetList);
		UpdatePreCompleteLevelIdSet((IList<int>)data.RoleCoopActivityData.PreCompleteIds);
	}

	public override bool GetExternalButtonRedPointState()
	{
		if (!IsAnyRoleHasRedDot())
		{
			return IsHasCoopSpRewardRedDot();
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsAnyRoleHasRedDot())
		{
			return IsHasCoopSpRewardRedDot();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (CoopSpRewardData coopSpRewardData in CoopSpRewardDataList)
		{
			if (coopSpRewardData.State != ECoopSpRewardState.Done)
			{
				return false;
			}
		}
		foreach (CoopRoleData value in CoopRoleDataDict.Values)
		{
			foreach (CoopLevelData value2 in value.CoopLevelDataDict.Values)
			{
				if (value2.State != ECoopLevelStatus.Done)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void InitCoopRoleItemDataList(IList<CoopRoleInfo> dataList)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		CoopRoleDataDict.Clear();
		foreach (CoopRoleInfo data in dataList)
		{
			int coopRoleId = data.CoopRoleId;
			CoopRoleData coopRoleData = new CoopRoleData(coopRoleId);
			CoopRoleDataDict[coopRoleId] = coopRoleData;
			IReadOnlyList<CoopRoleLevel> coopConfigAllLevel = CoopConfig.Instance.GetCoopConfigAllLevel(Id, coopRoleId);
			if (coopConfigAllLevel == null)
			{
				continue;
			}
			foreach (CoopRoleLevel item in coopConfigAllLevel)
			{
				CoopRoleLevel current2 = item;
				CoopLevelData value = new CoopLevelData(current2.Id);
				coopRoleData.CoopLevelDataDict[current2.Id] = value;
				CoopLevelDataDict[current2.Id] = value;
			}
			coopRoleData.UpdateCurLevel(data.RoleLevel, data.RewardLevel);
			if (data.FinishTime != 0L)
			{
				coopRoleData.SetMaxLevelTimeStamp(data.FinishTime);
			}
		}
		List<int> list = new List<int>(CoopRoleDataDict.Keys);
		list.Sort();
		Dictionary<int, CoopRoleData> dictionary = new Dictionary<int, CoopRoleData>();
		foreach (int item2 in list)
		{
			if (CoopRoleDataDict.TryGetValue(item2, out CoopRoleData value2))
			{
				dictionary[item2] = value2;
			}
		}
		CoopRoleDataDict = dictionary;
	}

	private void InitCoopLevelItemDataList(IList<CoopTaskCompleteInfo> dataList)
	{
		foreach (CoopTaskCompleteInfo data in dataList)
		{
			UpdateOneRoleLevelSubConditionData(data);
		}
	}

	private void InitCoopSpRewardDataList(IList<int> idList)
	{
		CoopSpRewardClaimedSet.Clear();
		foreach (int id in idList)
		{
			CoopSpRewardClaimedSet.Add(id);
		}
		UpdateCoopSpRewardDataList();
	}

	public void UpdatePreCompleteLevelIdSet(IList<int> preCompleteIds)
	{
		foreach (int preCompleteId in preCompleteIds)
		{
			PreCompleteLevelIdSet.Add(preCompleteId);
		}
		UpdateAllCoopRoleLevelDataState();
	}

	private void UpdateCoopSpRewardDataList()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CoopSpReward> coopSpRewardConfigByActivityId = CoopConfig.Instance.GetCoopSpRewardConfigByActivityId(Id);
		if (coopSpRewardConfigByActivityId == null)
		{
			return;
		}
		int curTotalCoopLevel = GetCurTotalCoopLevel();
		if (CoopSpRewardDataList.Count != coopSpRewardConfigByActivityId.Count)
		{
			CoopSpRewardDataList = new List<CoopSpRewardData>();
		}
		for (int i = 0; i < coopSpRewardConfigByActivityId.Count; i++)
		{
			CoopSpReward val = coopSpRewardConfigByActivityId[i];
			ECoopSpRewardState state = ECoopSpRewardState.Lock;
			if (CoopSpRewardClaimedSet.Contains(val.Id))
			{
				state = ECoopSpRewardState.Done;
			}
			else if (curTotalCoopLevel >= val.RoleLevelSum)
			{
				state = ECoopSpRewardState.Reward;
			}
			if (i < CoopSpRewardDataList.Count)
			{
				CoopSpRewardDataList[i].SetState(state);
			}
			else
			{
				CoopSpRewardDataList.Add(new CoopSpRewardData(val.Id, state));
			}
		}
	}

	public bool IsLevelPreComplete(int levelId)
	{
		return PreCompleteLevelIdSet.Contains(levelId);
	}

	public int GetCurTotalCoopLevel()
	{
		int num = 0;
		foreach (CoopRoleData coopRoleData in CoopRoleDataList)
		{
			num += coopRoleData.CurRoleLevel;
		}
		return num;
	}

	public bool UpdateOneRoleData(CoopRoleInfo data)
	{
		if (!CoopRoleDataDict.TryGetValue(data.CoopRoleId, out CoopRoleData value))
		{
			return false;
		}
		int curRoleLevel = value.CurRoleLevel;
		value.UpdateCurLevel(data.RoleLevel, data.RewardLevel);
		if (data.FinishTime != 0L)
		{
			value.SetMaxLevelTimeStamp(data.FinishTime);
		}
		UpdateCoopSpRewardDataList();
		if (curRoleLevel < data.RoleLevel)
		{
			return true;
		}
		return false;
	}

	public void UpdateOneRoleLevelSubConditionData(CoopTaskCompleteInfo data)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(data.CoopTaskId);
		if (coopTaskConfigById.HasValue)
		{
			CoopTaskConfig value = coopTaskConfigById.Value;
			int coopLevelId = value.CoopLevelId;
			if (CoopLevelDataDict.TryGetValue(coopLevelId, out CoopLevelData value2) && value2.IsHaveSubCondition)
			{
				value2.UpdateSubConditionState(data);
			}
		}
	}

	public void UpdateCoopRoleReward(int levelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(levelId);
		if (!coopConfigById.HasValue)
		{
			return;
		}
		CoopRoleLevel value = coopConfigById.Value;
		if (value.CoopRoleId != 0)
		{
			Dictionary<int, CoopRoleData> coopRoleDataDict = CoopRoleDataDict;
			value = coopConfigById.Value;
			if (coopRoleDataDict.TryGetValue(value.CoopRoleId, out CoopRoleData value2))
			{
				value2.CurRewardLevel = value2.CurRoleLevel;
				value2.UpdateAllCoopLevelDataState();
			}
		}
	}

	public void UpdateCoopSpRewardClaimed(List<int> rewardIds)
	{
		foreach (int rewardId in rewardIds)
		{
			CoopSpRewardClaimedSet.Add(rewardId);
		}
		UpdateCoopSpRewardDataList();
	}

	public CoopRoleData? GetRoleData(int roleId)
	{
		if (!CoopRoleDataDict.ContainsKey(roleId))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取Coop角色数据失败，roleId: {roleId}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value);
		return value;
	}

	public int GetRoleIndexByRoleId(int roleId)
	{
		int num = new List<int>(CoopRoleDataDict.Keys).IndexOf(roleId);
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取Coop角色索引失败，roleId: {roleId}", default(ReadOnlySpan<(string, object)>));
		}
		return num;
	}

	public int GetRoleIdByIndex(int index)
	{
		if (index < 0 || index >= CoopRoleDataList.Count)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取Coop角色Id失败，index: {index}", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		return CoopRoleDataList[index].RoleId;
	}

	public List<CoopLevelData>? GetCoopLevelDataListByRoleId(int roleId)
	{
		if (CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value))
		{
			return value.GetCoopLevelDataList();
		}
		Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取角色Coop等级数据列表失败，roleId: {roleId}", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public long GetRoleMaxLevelTimeStamp(int roleId)
	{
		return GetRoleData(roleId)?.MaxLevelTimeStamp ?? 0;
	}

	public CoopLevelData? GetCoopLevelData(int levelId)
	{
		if (!CoopLevelDataDict.ContainsKey(levelId))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取Coop等级数据失败，levelId: {levelId}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		CoopLevelDataDict.TryGetValue(levelId, out CoopLevelData value);
		return value;
	}

	public int GetRoleCurCoopLevel(int roleId)
	{
		if (CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value))
		{
			return value.CurRoleLevel;
		}
		Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取角色Coop等级失败，roleId: {roleId}，返回0", default(ReadOnlySpan<(string, object)>));
		return 0;
	}

	public int GetRoleCurCoopLevelId(int roleId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value);
		IReadOnlyList<CoopRoleLevel> coopConfigAllLevel = CoopConfig.Instance.GetCoopConfigAllLevel(Id, roleId);
		if (value == null || coopConfigAllLevel == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取角色Coop等级Id失败，roleData or allLevelConfig is null，roleId: {roleId}", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		Nullable val = null;
		foreach (CoopRoleLevel item in coopConfigAllLevel)
		{
			CoopRoleLevel current = item;
			if (current.CoopLevel == value.CurRoleLevel)
			{
				val = current;
				break;
			}
		}
		CoopRoleLevel val2;
		if (!val.HasValue)
		{
			val2 = coopConfigAllLevel[0];
			return val2.Id;
		}
		val2 = val.GetValueOrDefault();
		return val2.Id;
	}

	public int GetRoleCurCoopLevelIdFinalZero(int roleId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value);
		IReadOnlyList<CoopRoleLevel> coopConfigAllLevel = CoopConfig.Instance.GetCoopConfigAllLevel(Id, roleId);
		if (value == null || coopConfigAllLevel == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[Coop] 获取角色Coop等级Id失败，roleData or allLevelConfig is null，roleId: {roleId}", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		Nullable val = null;
		foreach (CoopRoleLevel item in coopConfigAllLevel)
		{
			CoopRoleLevel current = item;
			if (current.CoopLevel == value.CurRoleLevel)
			{
				val = current;
				break;
			}
		}
		if (!val.HasValue)
		{
			return 0;
		}
		CoopRoleLevel valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.Id;
	}

	public int GetClaimedRewardCount()
	{
		int num = 0;
		foreach (CoopSpRewardData coopSpRewardData in CoopSpRewardDataList)
		{
			if (coopSpRewardData.State == ECoopSpRewardState.Done)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsRoleCurCoopLevelMax(int roleId)
	{
		if (CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value))
		{
			return value.IsMaxLevel;
		}
		return false;
	}

	public bool IsAnyRoleHasRedDot()
	{
		foreach (CoopRoleData value in CoopRoleDataDict.Values)
		{
			if (IsRoleHasRedDot(value.RoleId))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsHasCoopSpRewardRedDot()
	{
		foreach (CoopSpRewardData coopSpRewardData in CoopSpRewardDataList)
		{
			if (coopSpRewardData.State == ECoopSpRewardState.Reward)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRoleHasRedDot(int roleId)
	{
		if (!CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value) || !value.IsUnLock)
		{
			return false;
		}
		if (IsRoleHasPhotoRedDot(roleId) || IsRoleHasCoopLevelRedDot(roleId))
		{
			return true;
		}
		return false;
	}

	public bool IsRoleHasPhotoRedDot(int roleId)
	{
		if (IsRoleCurCoopLevelMax(roleId))
		{
			if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)32) as ServerStorageSet).Has(roleId))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private bool IsRoleHasCoopLevelRedDot(int roleId)
	{
		CoopRoleDataDict.TryGetValue(roleId, out CoopRoleData value);
		foreach (CoopLevelData value2 in value.CoopLevelDataDict.Values)
		{
			if (value2.State == ECoopLevelStatus.Reward)
			{
				return true;
			}
			if (value2.IsShowDoingNew)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearRolePhotoRedDot(int roleId)
	{
	}

	public void UpdateAllCoopRoleLevelDataState()
	{
		foreach (CoopRoleData value in CoopRoleDataDict.Values)
		{
			value.UpdateAllCoopLevelDataState();
		}
	}
}
