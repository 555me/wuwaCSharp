using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityBlackCoastData : ActivityBaseData
{
	private Dictionary<int, BlackCoastProgressRewardData> ProgressRewardMap = new Dictionary<int, BlackCoastProgressRewardData>();

	private Dictionary<int, BlackCoastStageInfo> Stages = new Dictionary<int, BlackCoastStageInfo>();

	private int ProgressItemId;

	private int ProgressItemTotal;

	public int GetProgressItemId => ProgressItemId;

	protected override void OnInit(ActivityData data)
	{
		InitProgressReward();
		InitStages();
	}

	protected override void PhraseEx(ActivityData data)
	{
		BlackCoastThemeActivity blackCoastThemeActivityData = data.BlackCoastThemeActivityData;
		if (blackCoastThemeActivityData == null)
		{
			return;
		}
		StageUpdate((IReadOnlyList<BlackCoastThemeStageInfo>)blackCoastThemeActivityData.Stages);
		foreach (int activeRewardedId in blackCoastThemeActivityData.ActiveRewardedIds)
		{
			BlackCoastProgressRewardData progressRewardDataById = GetProgressRewardDataById(activeRewardedId);
			if (progressRewardDataById == null)
			{
				Log.Instance.Warn((ELogModule)199, (ELogAuthor)38, "[BlackCoastActivity] 奖励Id不存在", new ReadOnlySpan<(string, object)>(("RewardId", (object)activeRewardedId)));
			}
			else
			{
				progressRewardDataById.Achieved = true;
			}
		}
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return RewardRedDotState();
	}

	public bool RewardRedDotState()
	{
		if (!HasProgressRewardRedDot() && !HasStageRewardRedDot())
		{
			return HasAnyNewStageRedDot();
		}
		return true;
	}

	public int GetProgressItemCount()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(ProgressItemId);
	}

	public int GetProgressItemTotal()
	{
		return ProgressItemTotal;
	}

	public void InitProgressReward()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ProgressRewardMap.Clear();
		Nullable activityConfig = ActivityBlackCoastConfig.Instance.GetActivityConfig(Id);
		if (!activityConfig.HasValue)
		{
			return;
		}
		BlackCoastThemeConfig value = activityConfig.Value;
		ProgressItemId = value.ItemId;
		foreach (BlackCoastThemeRewardRe item in ActivityBlackCoastConfig.Instance.GetAllRewardConfigByActivityId(Id))
		{
			BlackCoastThemeRewardRe current = item;
			BlackCoastProgressRewardData blackCoastProgressRewardData = new BlackCoastProgressRewardData();
			blackCoastProgressRewardData.Id = current.Id;
			blackCoastProgressRewardData.Goal = current.Active;
			blackCoastProgressRewardData.DropId = current.DropId;
			blackCoastProgressRewardData.GetCurrentGoal = GetProgressItemCount;
			ProgressItemTotal = Math.Max(ProgressItemTotal, blackCoastProgressRewardData.Goal);
			ProgressRewardMap[current.Id] = blackCoastProgressRewardData;
		}
	}

	private int SortRewardData(BlackCoastProgressRewardData a, BlackCoastProgressRewardData b)
	{
		return a.Goal - b.Goal;
	}

	public BlackCoastProgressRewardData GetProgressRewardDataById(int id)
	{
		ProgressRewardMap.TryGetValue(id, out BlackCoastProgressRewardData value);
		return value;
	}

	public BlackCoastProgressRewardData[] GetAllProgressRewardData()
	{
		return NoLinq.OrderByToArray<BlackCoastProgressRewardData, int>((IEnumerable<BlackCoastProgressRewardData>)ProgressRewardMap.Values, (Func<BlackCoastProgressRewardData, int>)((BlackCoastProgressRewardData data) => data.Goal));
	}

	public int[] GetAllAvailableProgressRewardIds()
	{
		List<int> list = new List<int>();
		BlackCoastProgressRewardData[] allProgressRewardData = GetAllProgressRewardData();
		foreach (BlackCoastProgressRewardData blackCoastProgressRewardData in allProgressRewardData)
		{
			if (blackCoastProgressRewardData.GetState() == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(blackCoastProgressRewardData.Id);
			}
		}
		return list.ToArray();
	}

	public void SetProgressRewardDataGot(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			BlackCoastProgressRewardData progressRewardDataById = GetProgressRewardDataById(id);
			if (progressRewardDataById != null)
			{
				progressRewardDataById.Achieved = true;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasProgressRewardRedDot()
	{
		foreach (BlackCoastProgressRewardData value in ProgressRewardMap.Values)
		{
			if (value.GetState() == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public void SetTaskRewardGot(int stageId, int taskId)
	{
		Stages.TryGetValue(stageId, out BlackCoastStageInfo value);
		value.SetTaskRewardGot(taskId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private void InitStages()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Stages.Clear();
		IReadOnlyList<BlackCoastThemeStageRe> allStageConfigByActivityId = ActivityBlackCoastConfig.Instance.GetAllStageConfigByActivityId(Id);
		for (int i = 0; i < allStageConfigByActivityId.Count; i++)
		{
			BlackCoastThemeStageRe val = allStageConfigByActivityId[i];
			BlackCoastStageInfo value = new BlackCoastStageInfo(val.Id, i);
			Stages[val.Id] = value;
		}
	}

	public BlackCoastStageInfo GetStageById(int stageId)
	{
		Stages.TryGetValue(stageId, out BlackCoastStageInfo value);
		return value;
	}

	public BlackCoastStageInfo[] GetAllStages()
	{
		return NoLinq.OrderByToArray<BlackCoastStageInfo, int>((IEnumerable<BlackCoastStageInfo>)Stages.Values, (Func<BlackCoastStageInfo, int>)((BlackCoastStageInfo stage) => stage.StageId));
	}

	public int[] GetAllStagesId()
	{
		int[] array = NoLinq.ToArray<int>((IEnumerable<int>)Stages.Keys);
		Array.Sort(array);
		return array;
	}

	public void StageUpdate(IReadOnlyList<BlackCoastThemeStageInfo> stageInfoList)
	{
		foreach (BlackCoastThemeStageInfo stageInfo in stageInfoList)
		{
			Stages.TryGetValue(stageInfo.Id, out BlackCoastStageInfo value);
			if (value == null)
			{
				Log.Instance.Warn((ELogModule)199, (ELogAuthor)38, "[BlackCoastActivity] 活动Stage不存在", new ReadOnlySpan<(string, object)>(("Id", (object)stageInfo.Id)));
			}
			else
			{
				value.StageUpdate(stageInfo);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasStageRewardRedDot()
	{
		foreach (BlackCoastStageInfo value in Stages.Values)
		{
			if (value.GetRewardState())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyNewStageRedDot()
	{
		foreach (BlackCoastStageInfo value in Stages.Values)
		{
			if (value.StageState == EStageState.Active && ActivityModel.Instance.GetActivityCacheData(Id, 0, value.StageId, 0, 0) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasNewStageFlag(int stageId)
	{
		Stages.TryGetValue(stageId, out BlackCoastStageInfo value);
		if (value.StageState != EStageState.Active)
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, stageId, 0, 0) == 0;
	}

	public void SaveNewStageFlag(int stageId)
	{
		ActivityModel.Instance.SaveActivityData(Id, stageId, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public int? GetCurrentLockQuestId()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		BlackCoastStageInfo[] allStages = GetAllStages();
		foreach (BlackCoastStageInfo blackCoastStageInfo in allStages)
		{
			if (!blackCoastStageInfo.IsUnlock)
			{
				Nullable stageConfig = ActivityBlackCoastConfig.Instance.GetStageConfig(blackCoastStageInfo.StageId);
				if (!stageConfig.HasValue)
				{
					return null;
				}
				BlackCoastThemeStageRe value = stageConfig.Value;
				return value.QuestionId;
			}
		}
		return null;
	}

	public WeaponTrialData[] GetPreviewWeaponDataList()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		List<WeaponTrialData> list = new List<WeaponTrialData>();
		Nullable activityConfig = ActivityBlackCoastConfig.Instance.GetActivityConfig(Id);
		if (!activityConfig.HasValue)
		{
			return list.ToArray();
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			BlackCoastThemeConfig value = activityConfig.Value;
			if (num2 >= value.WeaponPreviewIdLength)
			{
				break;
			}
			value = activityConfig.Value;
			int trialId = value.WeaponPreviewId(num);
			WeaponTrialData weaponTrialData = new WeaponTrialData();
			weaponTrialData.SetTrialId(trialId);
			list.Add(weaponTrialData);
			num++;
		}
		return list.ToArray();
	}
}
