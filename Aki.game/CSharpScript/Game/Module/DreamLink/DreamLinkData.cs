using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkData : ActivityBaseData
{
	public List<RogueRoleInstData> RoleInstanceList = new List<RogueRoleInstData>();

	public Dictionary<int, DreamLinkRunTaskData> RunTaskMap = new Dictionary<int, DreamLinkRunTaskData>();

	public int MaxEnergy;

	private long LimitTimeRewardOpenTime;

	private long LimitTimeRewardEndTime;

	private List<int> UnlockMainFunction = new List<int>();

	private readonly Dictionary<int, DreamLinkRewardData> EnergyRewardMap = new Dictionary<int, DreamLinkRewardData>();

	private readonly Dictionary<int, DreamLinkRewardData> LimitTimeRewardMap = new Dictionary<int, DreamLinkRewardData>();

	private readonly Dictionary<int, DreamLinkRewardData> BossRewardMap = new Dictionary<int, DreamLinkRewardData>();

	private readonly Dictionary<int, List<DreamLinkRewardData>> BossTypeRewardMap = new Dictionary<int, List<DreamLinkRewardData>>();

	private readonly Dictionary<EDreamLinkRewardType, List<DreamLinkRewardData>> LimitTimeTypeRewardMap = new Dictionary<EDreamLinkRewardType, List<DreamLinkRewardData>>();

	private readonly Dictionary<int, DreamLinkBossInstanceData> BossInstDataMap = new Dictionary<int, DreamLinkBossInstanceData>();

	public int DungeonProgressRecord;

	protected override void OnInit(ActivityData data)
	{
		if (data.RogueWhiteCatData != null)
		{
			InitEnergyRewardData();
			InitBossRewardData();
			InitBossInstData();
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		RefreshDreamLinkData(data.RogueWhiteCatData);
	}

	public void UpdateData(RogueWhiteCatDataUpdateNotify data)
	{
		RefreshDreamLinkData(data.RogueWhiteCatData);
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (DreamLinkRewardData energyRewardData in GetEnergyRewardDataList())
		{
			if (energyRewardData.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		foreach (DreamLinkRewardData value in BossRewardMap.Values)
		{
			if (value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		foreach (DreamLinkRunTaskData value2 in RunTaskMap.Values)
		{
			if (value2.Status != EDreamLinkRunTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsDreamLinkFunctionUnlock(0))
		{
			if (!GetQuestRedDotState() && !CheckHasLimitTimeReward())
			{
				return CheckHasEnergyReward();
			}
			return true;
		}
		if (IsDreamLinkFunctionUnlock(1))
		{
			bool flag = CheckHasRunRedDot();
			if (flag)
			{
				return flag;
			}
		}
		if (IsDreamLinkFunctionUnlock(2))
		{
			bool flag2 = CheckDungeonRedDotState();
			if (flag2)
			{
				return flag2;
			}
		}
		if (IsDreamLinkFunctionUnlock(3))
		{
			bool flag3 = CheckHasBossReward() || CheckAllBossInstRedDotState();
			if (flag3)
			{
				return flag3;
			}
		}
		if (!CheckHasLimitTimeReward())
		{
			return CheckHasEnergyReward();
		}
		return true;
	}

	public override bool GetExternalButtonRedPointState()
	{
		if (!IsDreamLinkFunctionUnlock(0))
		{
			return GetQuestRedDotState();
		}
		return RedPointShowState;
	}

	private void RefreshDreamLinkData(RogueWhiteCatData? data)
	{
		if (data == null)
		{
			return;
		}
		MaxEnergy = data.MaxEnergy;
		RoleInstanceList = new List<RogueRoleInstData>((IEnumerable<RogueRoleInstData>)data.RogueRoleInstData);
		LimitTimeRewardOpenTime = data.LimitedStartTime;
		LimitTimeRewardEndTime = data.LimitedEndTime;
		DungeonProgressRecord = data.Record;
		RefreshEnergyDataState((IReadOnlyList<SignState>)data.SignStateList);
		RefreshBossRewardState((IReadOnlyList<SignState>)data.BossRewardStateList);
		RefreshAllLimitTimeReward((IEnumerable<RogueLimitedAward>)data.RogueLimitedAwards);
		UnlockMainFunction = new List<int>((IEnumerable<int>)data.UnlockButtons);
		foreach (RogueLevelPlayData rogueLevelPlayDatum in data.RogueLevelPlayData)
		{
			RefreshRunTask(rogueLevelPlayDatum);
		}
		foreach (int key in data.ScoreMap.Keys)
		{
			int value = data.ScoreMap[key];
			RefreshBossInstDataByInstId(key, value);
		}
		foreach (RogueBossInstData rogueBossInstData in data.RogueBossInstDatas)
		{
			RefreshBossInstDataByInstId(rogueBossInstData.InstId, null, rogueBossInstData.IsUnlock, rogueBossInstData.IsFinish, rogueBossInstData.UnlockTime);
			RefreshBossInstDataRole(rogueBossInstData.InstId);
		}
		RefreshRewardPerformance();
	}

	public void RefreshActivityRedDotState()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void RefreshRewardPerformance()
	{
		EventSystem.Instance.Emit(EEventName.DreamLinkRewardRefresh);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, GetBossRewardData());
		}
	}

	public void RefreshLimitRewardPerformance()
	{
		if (IsLimitTimeRewardOn())
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			EventSystem.Instance.Emit(EEventName.DreamLinkLimitRewardRefresh);
		}
	}

	public int GetLastUnFinishInst()
	{
		int result = 6;
		for (int i = 0; i < RoleInstanceList.Count; i++)
		{
			if (!RoleInstanceList[i].IsFinish)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public int GetLastUnlockInst()
	{
		int result = 0;
		for (int num = RoleInstanceList.Count - 1; num >= 0; num--)
		{
			if (RoleInstanceList[num].IsUnlock)
			{
				result = num;
				break;
			}
		}
		return result;
	}

	public int GetLastFinishInst()
	{
		int result = 0;
		for (int num = RoleInstanceList.Count - 1; num >= 0; num--)
		{
			if (RoleInstanceList[num].IsFinish)
			{
				result = num;
				break;
			}
		}
		return result;
	}

	public List<RogueRoleInstData> GetInstListByPages(int page, int pageSize)
	{
		int num = page * pageSize;
		int num2 = num + pageSize;
		return RoleInstanceList.GetRange(num, Math.Min(num2 - num, RoleInstanceList.Count - num));
	}

	public int GetRoleInstDataIndex(int instId)
	{
		return RoleInstanceList.FindIndex((RogueRoleInstData roleInst) => roleInst.InstId == instId);
	}

	public RogueRoleInstData? GetRoleInstDataByIndex(int index)
	{
		if (index < 0 || index >= RoleInstanceList.Count)
		{
			return null;
		}
		return RoleInstanceList[index];
	}

	public int GetCurrentCatProgress()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		RogueWhiteCat activityConfig = GetActivityConfig();
		foreach (RogueRoleInstData roleInstance in RoleInstanceList)
		{
			Nullable dreamLinkRoleDungeonConfig = DreamLinkConfig.Instance.GetDreamLinkRoleDungeonConfig(roleInstance.InstId);
			if (roleInstance.IsFinish)
			{
				int num2 = num;
				DreamLinkRoleDungeon value = dreamLinkRoleDungeonConfig.Value;
				num = num2 + value.AddProgress;
			}
		}
		return num + activityConfig.DungeonBaseProgress;
	}

	public RogueWhiteCat GetActivityConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return DreamLinkConfig.Instance.GetActivityConfig(Id).Value;
	}

	public bool IsDreamLinkInst(int id)
	{
		return RoleInstanceList.FindIndex((RogueRoleInstData roleInst) => roleInst.InstId == id) != -1;
	}

	public bool IsDreamLinkFunctionUnlock(int id)
	{
		return UnlockMainFunction.Contains(id);
	}

	public int GetFinishInstCount()
	{
		int num = 0;
		foreach (RogueRoleInstData roleInstance in RoleInstanceList)
		{
			if (roleInstance.IsFinish)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsAllInstFinished()
	{
		return GetFinishInstCount() == RoleInstanceList.Count;
	}

	public EDreamLinkStage GetInstStage()
	{
		if (GetFinishInstCount() >= 3)
		{
			return EDreamLinkStage.Second;
		}
		return EDreamLinkStage.First;
	}

	public IDreamLinkDungeonToggleItemParams GetDungeonToggleItemParams()
	{
		if (GetFinishInstCount() >= 3)
		{
			return new DreamLinkDungeonToggleItemParams
			{
				TextureBgPath = (UiResourceConfig.Instance.GetResourcePath("DreamLinkDungeonBgRed") ?? ""),
				TextureLightPath = (UiResourceConfig.Instance.GetResourcePath("DreamLinkDungeonLightRed") ?? ""),
				EffectColor = "#cff7ff"
			};
		}
		return new DreamLinkDungeonToggleItemParams
		{
			TextureBgPath = (UiResourceConfig.Instance.GetResourcePath("DreamLinkDungeonBgBlue") ?? ""),
			TextureLightPath = (UiResourceConfig.Instance.GetResourcePath("DreamLinkDungeonLightBlue") ?? ""),
			EffectColor = "#ffe5e7"
		};
	}

	public bool CheckDungeonRedDotStateByInstId(int instId)
	{
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, 2, instId, 0);
		int roleInstDataIndex = GetRoleInstDataIndex(instId);
		RogueRoleInstData val = RoleInstanceList[roleInstDataIndex];
		bool result = val.IsUnlock && !val.IsFinish;
		if (activityCacheData == 0)
		{
			return result;
		}
		if (TimeUtil.Instance.GetServerTime() - (double)activityCacheData > 259200.0)
		{
			return result;
		}
		return false;
	}

	public void SaveDungeonRedDotStateByInstId(int instId)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		ActivityModel.Instance.SaveActivityData(Id, 2, instId, 0, (int)serverTime);
		RefreshActivityRedDotState();
	}

	public bool CheckDungeonRedDotStateByPage(int page, int pageCount)
	{
		if (page < 0 || pageCount <= 0)
		{
			return false;
		}
		for (int i = page * pageCount; i < (page + 1) * pageCount && i < RoleInstanceList.Count; i++)
		{
			RogueRoleInstData val = RoleInstanceList[i];
			if (CheckDungeonRedDotStateByInstId(val.InstId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckDungeonRedDotState()
	{
		foreach (RogueRoleInstData roleInstance in RoleInstanceList)
		{
			if (CheckDungeonRedDotStateByInstId(roleInstance.InstId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetQuestRedDotState()
	{
		int unFinishPreGuideQuestId = GetUnFinishPreGuideQuestId();
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 6, unFinishPreGuideQuestId, 0) == 0;
	}

	public void SaveQuestRedDotState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = GetUnFinishPreGuideQuestId();
			ActivityModel.Instance.SaveActivityData(Id, 6, unFinishPreGuideQuestId, 0, 1);
			RefreshActivityRedDotState();
		}
	}

	public void SaveFirstCheckRedDotState(int functionId, int id = 0)
	{
		ActivityModel.Instance.SaveActivityData(Id, functionId, id, 0, 1);
		RefreshActivityRedDotState();
	}

	private void InitBossInstData()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		BossInstDataMap.Clear();
		RogueWhiteCat activityConfig = GetActivityConfig();
		int[] array = activityConfig.BossInstanceList();
		foreach (int num in array)
		{
			Nullable rogueBossInstanceConfig = DreamLinkConfig.Instance.GetRogueBossInstanceConfig(num);
			RogueBossInstance value = rogueBossInstanceConfig.Value;
			int instanceId = value.InstanceId;
			value = rogueBossInstanceConfig.Value;
			DreamLinkBossInstanceData value2 = new DreamLinkBossInstanceData(num, instanceId, value.ConditionGroupId);
			BossInstDataMap.Add(instanceId, value2);
		}
	}

	private void RefreshBossInstDataByInstId(int instId, int? score = null, bool? isUnlock = null, bool? isFinished = null, long? unlockTime = null)
	{
		if (BossInstDataMap.TryGetValue(instId, out DreamLinkBossInstanceData value))
		{
			if (score.HasValue)
			{
				value.Score = score.Value;
			}
			if (isUnlock.HasValue)
			{
				value.IsUnlock = isUnlock.Value;
			}
			if (isFinished.HasValue)
			{
				value.IsFinished = isFinished.Value;
			}
			if (unlockTime.HasValue)
			{
				value.UnlockTime = unlockTime.Value;
			}
		}
	}

	private void RefreshBossInstDataRole(int instId)
	{
		if (BossInstDataMap.TryGetValue(instId, out DreamLinkBossInstanceData value))
		{
			for (int i = 0; i < 3; i++)
			{
				int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, instId, i, 0);
				value.SetBossRoleIdByIndex(i, activityCacheData);
			}
		}
	}

	public List<DreamLinkBossInstanceData> GetAllBossInstData()
	{
		return NoLinq.OrderByToList<DreamLinkBossInstanceData, int>((IEnumerable<DreamLinkBossInstanceData>)BossInstDataMap.Values, (Func<DreamLinkBossInstanceData, int>)((DreamLinkBossInstanceData data) => data.TypeId));
	}

	public void FixBossRoleId(int instId)
	{
		List<int> allBossRoleId = GetAllBossRoleId(instId);
		for (int i = 0; i < allBossRoleId.Count; i++)
		{
			int num = allBossRoleId[i];
			if (RoleModel.Instance.IsMainRole(num) && num != RoleModel.Instance.GetCurSelectMainRoleId())
			{
				SetBossRoleId(instId, i, 0);
			}
		}
	}

	public int GetBossRoleId(int instId, int index)
	{
		return BossInstDataMap[instId].GetBossRoleIdByIndex(index);
	}

	public void SetBossRoleId(int instId, int index, int roleId)
	{
		BossInstDataMap[instId].SetBossRoleIdByIndex(index, roleId);
		ActivityModel.Instance.SaveActivityData(Id, instId, index, 0, roleId);
	}

	public List<int> GetAllBossRoleId(int instId)
	{
		return new List<int>(BossInstDataMap[instId].GetBossRoleIdList());
	}

	public bool CheckAllBossInstRedDotState()
	{
		foreach (DreamLinkBossInstanceData value in BossInstDataMap.Values)
		{
			if (value.IsUnlock && ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, value.InstId, 0) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetBossInstRedDotState(int instId)
	{
		if (!BossInstDataMap[instId].IsUnlock)
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, instId, 0) == 0;
	}

	public void SaveBossInstRedDotState(int instId)
	{
		if (BossInstDataMap[instId].IsUnlock)
		{
			ActivityModel.Instance.SaveActivityData(Id, 3, instId, 0, 1);
			RefreshActivityRedDotState();
		}
	}

	public void SetRunTaskDone(int id)
	{
		RunTaskMap[id].Status = EDreamLinkRunTaskState.FinishedAndClaimed;
	}

	public List<DreamLinkRunTaskData> GetDreamLinkRunTaskDataList()
	{
		return NoLinq.OrderByToList<DreamLinkRunTaskData, int>((IEnumerable<DreamLinkRunTaskData>)RunTaskMap.Values, (Func<DreamLinkRunTaskData, int>)((DreamLinkRunTaskData data) => data.Id));
	}

	public bool IsDreamLinkRunMarkShow(int markId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldRunConfigByMarkId = DreamLinkConfig.Instance.GetWorldRunConfigByMarkId(markId);
		if (!worldRunConfigByMarkId.HasValue)
		{
			return false;
		}
		Dictionary<int, DreamLinkRunTaskData> runTaskMap = RunTaskMap;
		DreamLinkWorldRun value = worldRunConfigByMarkId.Value;
		if (!runTaskMap.TryGetValue(value.Id, out DreamLinkRunTaskData value2))
		{
			return false;
		}
		return value2.Status > EDreamLinkRunTaskState.Lock;
	}

	public bool CheckHasRunRedDot()
	{
		foreach (DreamLinkRunTaskData value in RunTaskMap.Values)
		{
			switch (value.Status)
			{
			case EDreamLinkRunTaskState.Active:
				if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, value.Id, 0) == 0)
				{
					return true;
				}
				break;
			case EDreamLinkRunTaskState.FinishedAndUnclaimed:
				return true;
			}
		}
		return false;
	}

	public bool GetRunRedDotState(int id)
	{
		DreamLinkRunTaskData dreamLinkRunTaskData = RunTaskMap[id];
		return dreamLinkRunTaskData.Status switch
		{
			EDreamLinkRunTaskState.Active => ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, dreamLinkRunTaskData.Id, 0) == 0, 
			EDreamLinkRunTaskState.FinishedAndUnclaimed => true, 
			_ => false, 
		};
	}

	public bool CheckHasRunFinished()
	{
		foreach (DreamLinkRunTaskData value in RunTaskMap.Values)
		{
			if (value.Status == EDreamLinkRunTaskState.Active || value.Status == EDreamLinkRunTaskState.Lock)
			{
				return false;
			}
		}
		return true;
	}

	private DreamLinkRunTaskData? CreateRunTask(int id)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldRunConfig = DreamLinkConfig.Instance.GetWorldRunConfig(id);
		if (!worldRunConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "[DreamLink] RunTask Config Error", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return null;
		}
		DreamLinkRunTaskData dreamLinkRunTaskData = new DreamLinkRunTaskData(id);
		DreamLinkWorldRun value = worldRunConfig.Value;
		dreamLinkRunTaskData.ConditionGroupId = value.ConditionGroupId;
		value = worldRunConfig.Value;
		dreamLinkRunTaskData.TitleTextId = value.Title;
		RewardConfig instance = RewardConfig.Instance;
		value = worldRunConfig.Value;
		dreamLinkRunTaskData.RewardList = instance.GetDropPackagePreviewItemList(value.RewardId);
		value = worldRunConfig.Value;
		dreamLinkRunTaskData.MarkId = value.MarkId;
		RunTaskMap.Add(id, dreamLinkRunTaskData);
		return dreamLinkRunTaskData;
	}

	private void RefreshRunTask(RogueLevelPlayData runTaskData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		if (!RunTaskMap.TryGetValue(runTaskData.Index, out DreamLinkRunTaskData value))
		{
			value = CreateRunTask(runTaskData.Index);
			if (value == null)
			{
				return;
			}
		}
		value.PlayTime = runTaskData.Record;
		value.UnlockTime = runTaskData.UnlockTime;
		SignState reward = runTaskData.Reward;
		switch ((int)reward)
		{
		case 0:
			value.Status = (runTaskData.IsUnlock ? EDreamLinkRunTaskState.Active : EDreamLinkRunTaskState.Lock);
			break;
		case 1:
			value.Status = EDreamLinkRunTaskState.FinishedAndUnclaimed;
			break;
		case 2:
			value.Status = EDreamLinkRunTaskState.FinishedAndClaimed;
			break;
		}
	}

	public int GetEnergyItemId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		return activityConfig.EnergyId;
	}

	public int GetEnergyItemCount()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(GetEnergyItemId());
	}

	public List<DreamLinkRewardData> GetEnergyRewardDataList()
	{
		return NoLinq.OrderByToList<DreamLinkRewardData, int>((IEnumerable<DreamLinkRewardData>)EnergyRewardMap.Values, (Func<DreamLinkRewardData, int>)((DreamLinkRewardData data) => data.Id));
	}

	public bool CheckHasEnergyReward()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 5, 0, 0) == 0)
		{
			return true;
		}
		foreach (DreamLinkRewardData value in EnergyRewardMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private void InitEnergyRewardData()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		EnergyRewardMap.Clear();
		RogueWhiteCat activityConfig = GetActivityConfig();
		int[] array = activityConfig.Rewards();
		foreach (int num in array)
		{
			Nullable energyRewardConfig = DreamLinkConfig.Instance.GetEnergyRewardConfig(num);
			DreamLinkRewardData dreamLinkRewardData = new DreamLinkRewardData(num);
			dreamLinkRewardData.Status = EActivityTaskState.Active;
			RogueWhiteCatReward value = energyRewardConfig.Value;
			dreamLinkRewardData.Target = value.NeedEnergy;
			EnergyRewardMap.Add(num, dreamLinkRewardData);
		}
	}

	private void RefreshEnergyDataState(IReadOnlyList<SignState> rewardStateList)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		for (int i = 0; i < rewardStateList.Count; i++)
		{
			int id = activityConfig.Rewards(i);
			RefreshEnergyRewardData(id, DreamLinkDefine.signStateResolver[rewardStateList[i]]);
		}
	}

	public void RefreshEnergyRewardData(int id, EActivityTaskState status)
	{
		if (EnergyRewardMap.TryGetValue(id, out DreamLinkRewardData value))
		{
			value.Status = status;
		}
	}

	private void InitBossRewardData()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		BossRewardMap.Clear();
		BossTypeRewardMap.Clear();
		RogueWhiteCat activityConfig = GetActivityConfig();
		int[] array = activityConfig.BossRewards();
		foreach (int num in array)
		{
			DreamLinkRewardData dreamLinkRewardData = new DreamLinkRewardData(num);
			dreamLinkRewardData.Status = EActivityTaskState.Active;
			Nullable bossRewardConfig = DreamLinkConfig.Instance.GetBossRewardConfig(num);
			Dictionary<int, List<DreamLinkRewardData>> bossTypeRewardMap = BossTypeRewardMap;
			RogueWhiteCatBossReward value = bossRewardConfig.Value;
			if (!bossTypeRewardMap.TryGetValue(value.InstanceType, out List<DreamLinkRewardData> value2))
			{
				value2 = new List<DreamLinkRewardData>();
				Dictionary<int, List<DreamLinkRewardData>> bossTypeRewardMap2 = BossTypeRewardMap;
				value = bossRewardConfig.Value;
				bossTypeRewardMap2.Add(value.InstanceType, value2);
			}
			value2.Add(dreamLinkRewardData);
			BossRewardMap.Add(num, dreamLinkRewardData);
		}
	}

	private void RefreshBossRewardState(IReadOnlyList<SignState> rewardStateList)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		for (int i = 0; i < rewardStateList.Count; i++)
		{
			int id = activityConfig.BossRewards(i);
			RefreshBossRewardData(id, DreamLinkDefine.signStateResolver[rewardStateList[i]]);
		}
	}

	public void RefreshBossRewardData(int id, EActivityTaskState status)
	{
		if (BossRewardMap.TryGetValue(id, out DreamLinkRewardData value))
		{
			value.Status = status;
		}
	}

	public IActivityRewardViewData GetBossRewardData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		List<IActivityRewardDataPage> list = new List<IActivityRewardDataPage>();
		foreach (int key in activityConfig.BossTabText().Keys)
		{
			List<IActivityRewardData> list2 = new List<IActivityRewardData>();
			if (BossTypeRewardMap.TryGetValue(key, out List<DreamLinkRewardData> value))
			{
				foreach (DreamLinkRewardData item2 in value)
				{
					IActivityRewardData bossRewardViewData = GetBossRewardViewData(item2);
					list2.Add(bossRewardViewData);
				}
			}
			list2.Sort(SortReward);
			ActivityRewardDataPage item = new ActivityRewardDataPage
			{
				TabName = GetRewardTabNameByType(key),
				DataList = list2
			};
			list.Add(item);
		}
		return new ActivityRewardViewData
		{
			DataPageList = list,
			Source = EActivityRewardSource.DreamLink
		};
	}

	private string GetRewardTabNameByType(int type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		string value;
		return ConfigMultiTextLang.GetLocalTextNew(activityConfig.BossTabText().TryGetValue(type, out value) ? value : "", (string)null) ?? "";
	}

	private IActivityRewardData GetBossRewardViewData(DreamLinkRewardData data)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossRewardConfig = DreamLinkConfig.Instance.GetBossRewardConfig(data.Id);
		EActivityRewardState rewardState = EActivityRewardState.Disabled;
		string text = "";
		Action clickFunction = () =>
		{
		};
		bool value = false;
		switch (data.Status)
		{
		case EActivityTaskState.Active:
			text = "Text_DaMaoZhan_OnProgress";
			break;
		case EActivityTaskState.FinishedAndUnclaimed:
			rewardState = EActivityRewardState.Enable;
			text = "Text_DaMaoZhan_Gain";
			value = true;
			clickFunction = () =>
			{
				DreamLinkController.Instance.BossRewardRequest(data.Id);
			};
			break;
		case EActivityTaskState.FinishedAndClaimed:
			rewardState = EActivityRewardState.Claimed;
			break;
		}
		if (!StringUtils.IsEmpty(text))
		{
			text = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? "";
		}
		ActivityRewardData activityRewardData = new ActivityRewardData
		{
			Id = data.Id,
			NameText = ""
		};
		RogueWhiteCatBossReward value2 = bossRewardConfig.Value;
		activityRewardData.NameTextId = value2.Title;
		value2 = bossRewardConfig.Value;
		activityRewardData.RewardList = GetPreviewReward(value2.DropId).ToArray();
		activityRewardData.RewardState = rewardState;
		activityRewardData.RewardButtonText = text;
		activityRewardData.RewardButtonRedDot = value;
		activityRewardData.ClickFunction = clickFunction;
		return activityRewardData;
	}

	private int SortReward(IActivityRewardData a, IActivityRewardData b)
	{
		DreamLinkRewardData dreamLinkRewardData = BossRewardMap[a.Id.Value];
		DreamLinkRewardData dreamLinkRewardData2 = BossRewardMap[b.Id.Value];
		if (dreamLinkRewardData.Status == dreamLinkRewardData2.Status)
		{
			return dreamLinkRewardData.Id - dreamLinkRewardData2.Id;
		}
		return dreamLinkRewardData.Status - dreamLinkRewardData2.Status;
	}

	public bool CheckHasBossReward()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 7, 0, 0) == 0)
		{
			return true;
		}
		foreach (DreamLinkRewardData value in BossRewardMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public int GetLimitTimeRewardTypeLength()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		return activityConfig.TabTextLength;
	}

	public void RefreshAllLimitTimeReward(IEnumerable<RogueLimitedAward> data)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		foreach (RogueLimitedAward datum in data)
		{
			RefreshLimitTimeRewardData(datum.ConfigId, DreamLinkDefine.signStateResolver[datum.SignState], datum.CurProgress, datum.MaxProgress);
		}
	}

	public void RefreshLimitTimeRewardData(int id, EActivityTaskState status, int? current = null, int? target = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!LimitTimeRewardMap.TryGetValue(id, out DreamLinkRewardData value))
		{
			value = new DreamLinkRewardData(id);
			LimitTimeRewardMap.Add(id, value);
			Nullable limitTimeRewardConfig = DreamLinkConfig.Instance.GetLimitTimeRewardConfig(id);
			Dictionary<EDreamLinkRewardType, List<DreamLinkRewardData>> limitTimeTypeRewardMap = LimitTimeTypeRewardMap;
			RogueLimitTimeReward value2 = limitTimeRewardConfig.Value;
			if (!limitTimeTypeRewardMap.TryGetValue((EDreamLinkRewardType)value2.Type, out List<DreamLinkRewardData> value3))
			{
				value3 = new List<DreamLinkRewardData>();
				Dictionary<EDreamLinkRewardType, List<DreamLinkRewardData>> limitTimeTypeRewardMap2 = LimitTimeTypeRewardMap;
				value2 = limitTimeRewardConfig.Value;
				limitTimeTypeRewardMap2.Add((EDreamLinkRewardType)value2.Type, value3);
			}
			value3.Add(value);
		}
		if (current.HasValue)
		{
			value.Current = current.Value;
		}
		if (target.HasValue)
		{
			value.Target = target.Value;
		}
		value.Status = status;
	}

	private int SortTargetData(DreamLinkRewardData a, DreamLinkRewardData b)
	{
		if (a.Status == b.Status)
		{
			return a.Id - b.Id;
		}
		return a.Status - b.Status;
	}

	public long GetLimitTimeEndTime()
	{
		return LimitTimeRewardEndTime;
	}

	public bool IsLimitTimeRewardOn()
	{
		if (!IsUnLock())
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)LimitTimeRewardOpenTime && serverTime <= (double)LimitTimeRewardEndTime)
		{
			return true;
		}
		return false;
	}

	public bool CheckHasLimitTimeReward()
	{
		if (!IsLimitTimeRewardOn())
		{
			return false;
		}
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, 0, 0) == 0)
		{
			return true;
		}
		foreach (DreamLinkRewardData value in LimitTimeRewardMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHasLimitTimeTabReward(int tabId)
	{
		if (!IsLimitTimeRewardOn())
		{
			return false;
		}
		if (LimitTimeTypeRewardMap.TryGetValue((EDreamLinkRewardType)tabId, out List<DreamLinkRewardData> value))
		{
			foreach (DreamLinkRewardData item in value)
			{
				if (item.Status == EActivityTaskState.FinishedAndUnclaimed)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Tuple<string, string> GetTypeInfoByTabId(int tabId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		string item = (activityConfig.TabText().TryGetValue(tabId, out var value) ? value : "");
		string item2 = (activityConfig.TabIcon().TryGetValue(tabId, out var value2) ? value2 : "");
		return Tuple.Create(item, item2);
	}

	public List<DreamLinkRewardData> GetLimitTimeRewardListByTabId(int tabId)
	{
		if (!LimitTimeTypeRewardMap.TryGetValue((EDreamLinkRewardType)tabId, out List<DreamLinkRewardData> value))
		{
			return new List<DreamLinkRewardData>();
		}
		value.Sort(SortTargetData);
		return value;
	}

	public int GetPreviewWeaponId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RogueWhiteCat activityConfig = GetActivityConfig();
		return activityConfig.WeaponPreviewId;
	}
}
