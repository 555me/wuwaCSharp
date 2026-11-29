using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class DailyActivityModel : ModelBase
{
	public readonly struct LivenessUnionExpBonusSplitRule
	{
		public int BonusPercent { get; init; }
	}

	private int Activity;

	private int MaxActivity;

	private Dictionary<int, DailyActivityDefine.IActivityGoalData> GoalDataMap = new Dictionary<int, DailyActivityDefine.IActivityGoalData>();

	private List<DailyActiveTaskData> TaskDataList = new List<DailyActiveTaskData>();

	private long DayEnd;

	private RewardPopupData? RewardPopupData;

	public int AreaId;

	public List<RewardItemData>? ShowRewardList;

	private static DailyActivityModel? _Instance;

	public int ActivityValue => Activity;

	public int ActivityMaxValue => MaxActivity;

	public Dictionary<int, DailyActivityDefine.IActivityGoalData> DailyActivityGoalMap => GoalDataMap;

	public List<DailyActiveTaskData> DailyActivityTaskList => TaskDataList;

	public long DayEndTime => DayEnd;

	public RewardPopupData? RewardData
	{
		get
		{
			return RewardPopupData;
		}
		set
		{
			RewardPopupData = value;
		}
	}

	public static DailyActivityModel Instance => _Instance;

	public bool ShouldShowLivenessRewardDoubleTag(int itemConfigId)
	{
		if (itemConfigId == 1)
		{
			return IsUnionExpDoubleBonusActive();
		}
		return false;
	}

	public bool IsUnionExpDoubleBonusActive()
	{
		return GetUnionExpDoubleBonusEndTime() > 0;
	}

	public long GetUnionExpDoubleBonusEndTime()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)108);
		double serverTime = TimeUtil.Instance.GetServerTime();
		long num = 0L;
		foreach (ActivityBaseData item in currentActivitiesByType)
		{
			if (item is ActivityNewPlayerSupportActivityV2Data activityNewPlayerSupportActivityV2Data && activityNewPlayerSupportActivityV2Data.CheckIfInShowTime())
			{
				long nbLivenessEndShowTime = activityNewPlayerSupportActivityV2Data.NbLivenessEndShowTime;
				if (nbLivenessEndShowTime > 0 && serverTime < (double)nbLivenessEndShowTime && nbLivenessEndShowTime > num)
				{
					num = nbLivenessEndShowTime;
				}
			}
		}
		return num;
	}

	public bool TryGetActiveLivenessUnionExpBonusSplitRule(out LivenessUnionExpBonusSplitRule rule)
	{
		rule = default;
		if (!IsUnionExpDoubleBonusActive())
		{
			return false;
		}
		rule = new LivenessUnionExpBonusSplitRule
		{
			BonusPercent = 50
		};
		return true;
	}

	public string? GetUnionExpDoubleBonusRemainArgForBanner()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		long unionExpDoubleBonusEndTime = GetUnionExpDoubleBonusEndTime();
		if (unionExpDoubleBonusEndTime <= 0)
		{
			return null;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)unionExpDoubleBonusEndTime - serverTime, 0.0);
		if (num <= 0.0)
		{
			return null;
		}
		if (num <= TimeUtil.Instance.Minute)
		{
			return ConfigMultiTextLang.GetLocalTextNew("Text_RefreshText_Text01", (string)null) ?? "";
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2).CountDownText ?? "";
	}

	protected override bool OnInit()
	{
		return true;
	}

	public void EmitDailyActivityStateCheck()
	{
		EventSystem.Instance.Emit(EEventName.DailyActivityStateNotify);
	}

	public int? GetWeeklyChallengeRefreshTime()
	{
		return ((ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)53)).Get(999);
	}

	public void SetWeeklyChallengeRefreshTime(int time)
	{
		((ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)53)).Set(999, time);
	}

	public int? GetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab tab)
	{
		return ((ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)53)).Get((int)tab);
	}

	public void SetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab tab, int time)
	{
		((ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)53)).Set((int)tab, time);
	}

	public void MarkWeeklyPlayOpened()
	{
		long weeklyEndTime = WeeklyChallengeModel.Instance.WeeklyEndTime;
		if (weeklyEndTime > 0 && GetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab.Weekly).GetValueOrDefault() != weeklyEndTime)
		{
			SetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab.Weekly, (int)weeklyEndTime);
			EventSystem.Instance.Emit(EEventName.WeeklyChallengeRefreshRedDotChanged);
		}
	}

	public void InitGoalData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		GoalDataMap = new Dictionary<int, DailyActivityDefine.IActivityGoalData>();
		IReadOnlyList<Liveness> allActivityGoalData = DailyActivityConfig.Instance.GetAllActivityGoalData();
		foreach (Liveness item in allActivityGoalData)
		{
			Liveness current = item;
			Dictionary<int, int> dropShowInfo = DailyActivityConfig.Instance.GetDropShowInfo(current.DropId);
			List<TItem> list = new List<TItem>();
			foreach (KeyValuePair<int, int> item2 in dropShowInfo)
			{
				int key = item2.Key;
				int value = item2.Value;
				list.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value));
			}
			ActivityGoalData value2 = new ActivityGoalData
			{
				Id = current.Id,
				Goal = current.Goal,
				Rewards = list,
				Achieved = false,
				State = EDailyActiveState.Unfinished
			};
			GoalDataMap.Add(current.Id, value2);
		}
		Liveness val = allActivityGoalData[allActivityGoalData.Count - 1];
		MaxActivity = val.Goal;
	}

	public List<int> GetCanRewardIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in DailyActivityGoalMap)
		{
			if (item.Value.State == EDailyActiveState.FinishedAndNotTaken)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public void RefreshActivityInfo(int[] goalIds)
	{
		foreach (int key in goalIds)
		{
			if (GoalDataMap.TryGetValue(key, out DailyActivityDefine.IActivityGoalData value))
			{
				value.Achieved = true;
				value.State = GetActivityGoalState(value.Goal, isClaimed: true);
			}
		}
		EventSystem.Instance.Emit(EEventName.DailyActivityRewardTake, (IReadOnlyList<int>)goalIds);
		EmitDailyActivityStateCheck();
	}

	public void RefreshActivityValue(int value)
	{
		Activity = value;
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in GoalDataMap)
		{
			DailyActivityDefine.IActivityGoalData value2 = item.Value;
			value2.State = GetActivityGoalState(value2.Goal, value2.Achieved);
		}
		EventSystem.Instance.Emit(EEventName.DailyActivityValueChange, Activity);
		EmitDailyActivityStateCheck();
	}

	public List<TItem> GetActivityRewardById(int id)
	{
		return GoalDataMap[id].Rewards;
	}

	public void RefreshDailyActivityData(LivenessInfo activityInfo)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Activity = ((activityInfo != null) ? activityInfo.LivenessCount : 0);
		DayEnd = ((activityInfo != null) ? activityInfo.DayEnd : 0);
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in GoalDataMap)
		{
			DailyActivityDefine.IActivityGoalData value = item.Value;
			value.State = GetActivityGoalState(isClaimed: value.Achieved = activityInfo.RewardedLiveness.Contains(value.Id), goalValue: value.Goal);
		}
		AreaId = activityInfo.AreaId;
		TaskDataList.Clear();
		foreach (LivenessTask task in activityInfo.Tasks)
		{
			DailyActiveTaskData dailyActiveTaskData = new DailyActiveTaskData();
			dailyActiveTaskData.TaskId = task.Id;
			dailyActiveTaskData.CurrentProgress = task.Current;
			dailyActiveTaskData.TargetProgress = task.Target;
			dailyActiveTaskData.IsFunctionUnlock = task.IsConditionUnlock;
			if (!task.IsFinished)
			{
				dailyActiveTaskData.TaskState = EDailyActiveState.Unfinished;
			}
			else if (!task.IsTaken)
			{
				dailyActiveTaskData.TaskState = EDailyActiveState.FinishedAndNotTaken;
			}
			else
			{
				dailyActiveTaskData.TaskState = EDailyActiveState.FinishedAndTaken;
			}
			LivenessTask value2 = DailyActivityConfig.Instance.GetActivityTaskConfigById(task.Id).Value;
			dailyActiveTaskData.Sort = value2.SortRank;
			List<TItem> list = new List<TItem>();
			foreach (var (itemId, count) in value2.TaskReward())
			{
				list.Add(new TItem(new InventoryDefine.GetItemData(itemId, 0), count));
			}
			dailyActiveTaskData.RewardItemList = list;
			TaskDataList.Add(dailyActiveTaskData);
		}
		SortTaskDataList();
		EventSystem.Instance.Emit(EEventName.DailyActivityRefresh);
		EmitDailyActivityStateCheck();
	}

	public void UpdateDailyActivityData(LivenessInfo activityInfo)
	{
		Activity = ((activityInfo != null) ? activityInfo.LivenessCount : 0);
		foreach (int item in activityInfo.RewardedLiveness)
		{
			if (GoalDataMap.TryGetValue(item, out DailyActivityDefine.IActivityGoalData value))
			{
				value.Achieved = true;
				value.State = GetActivityGoalState(value.Goal, isClaimed: true);
			}
		}
		AreaId = activityInfo.AreaId;
		foreach (LivenessTask task in activityInfo.Tasks)
		{
			DailyActiveTaskData dailyActiveTaskData = null;
			foreach (DailyActiveTaskData taskData in TaskDataList)
			{
				if (taskData.TaskId == task.Id)
				{
					dailyActiveTaskData = taskData;
					break;
				}
			}
			dailyActiveTaskData.CurrentProgress = task.Current;
			if (!task.IsFinished)
			{
				dailyActiveTaskData.TaskState = EDailyActiveState.Unfinished;
			}
			else if (!task.IsTaken)
			{
				dailyActiveTaskData.TaskState = EDailyActiveState.FinishedAndNotTaken;
			}
			else
			{
				dailyActiveTaskData.TaskState = EDailyActiveState.FinishedAndTaken;
			}
		}
		SortTaskDataList();
		EventSystem.Instance.Emit(EEventName.DailyActivityTaskUpdate);
		EmitDailyActivityStateCheck();
	}

	public void SortTaskDataList()
	{
		TaskDataList.Sort((DailyActiveTaskData a, DailyActiveTaskData b) =>
		{
			int result = ((a.TaskState == b.TaskState) ? ((a.Sort == b.Sort) ? (a.TaskId.Value - b.TaskId.Value) : (a.Sort - b.Sort)) : (a.TaskState - b.TaskState));
			return result;
		});
	}

	public EDailyActiveState GetActivityGoalState(int goalValue, bool isClaimed)
	{
		EDailyActiveState result = EDailyActiveState.Unfinished;
		if (isClaimed)
		{
			result = EDailyActiveState.FinishedAndTaken;
		}
		else if (ActivityValue >= goalValue)
		{
			result = EDailyActiveState.FinishedAndNotTaken;
		}
		return result;
	}

	private bool CheckIsTaskRewardWaitTake()
	{
		if (Activity >= MaxActivity)
		{
			return false;
		}
		foreach (DailyActiveTaskData dailyActivityTask in DailyActivityTaskList)
		{
			if (dailyActivityTask.TaskState == EDailyActiveState.FinishedAndNotTaken)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckIsActivityRewardWaitTake()
	{
		bool result = false;
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in GoalDataMap)
		{
			if (item.Value.State == EDailyActiveState.FinishedAndNotTaken)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckIsRewardWaitTake()
	{
		if (!CheckIsTaskRewardWaitTake())
		{
			return CheckIsActivityRewardWaitTake();
		}
		return true;
	}

	public bool CheckIsFinish()
	{
		return Activity >= MaxActivity;
	}

	public int GetLastNotTaken()
	{
		int result = 0;
		List<int> list = new List<int>(DailyActivityGoalMap.Keys);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int key = list[num];
			if (DailyActivityGoalMap.TryGetValue(key, out DailyActivityDefine.IActivityGoalData value) && value.State == EDailyActiveState.FinishedAndNotTaken)
			{
				result = num + 1;
				break;
			}
		}
		return result;
	}

	public static DailyActivityModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DailyActivityModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DailyActivityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
