using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityDailyAdventureData : ActivityBaseData
{
	private const int DAILY_TIME_FLAG = 1;

	public int ProgressPoint;

	private readonly Dictionary<int, DailyAdventureRewardData> PointRewardMap = new Dictionary<int, DailyAdventureRewardData>();

	private readonly Dictionary<int, DailyAdventureTaskData> TaskInfoMap = new Dictionary<int, DailyAdventureTaskData>();

	public void SetProgressPoint(int pt)
	{
		ProgressPoint = pt;
		foreach (DailyAdventureRewardData value in PointRewardMap.Values)
		{
			value.RefreshState(value.RewardState == ERewardState.FinishedAndClaimed, ProgressPoint);
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityDailyAdventureConfig = ActivityDailyAdventureConfig.Instance.GetActivityDailyAdventureConfig(Id);
		if (!activityDailyAdventureConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[日常探险活动] 活动数据未找到", new ReadOnlySpan<(string, object)>(("ActivityId", (object)Id)));
			return;
		}
		DailyAdventureActivity value = activityDailyAdventureConfig.Value;
		CreatePointRewardMap(value.GetRewardListArray());
		DailyAdventureActivityData dailyAdventureActivityData = data.DailyAdventureActivityData;
		if (dailyAdventureActivityData == null)
		{
			return;
		}
		ProgressPoint = InventoryModel.Instance.GetItemCountByConfigId(13);
		TaskInfoMap.Clear();
		foreach (DailyAdventureActivityTask dailyAdventureActivityTask in dailyAdventureActivityData.DailyAdventureActivityTasks)
		{
			DailyAdventureTaskData dailyAdventureTaskData = new DailyAdventureTaskData();
			dailyAdventureTaskData.TaskId = dailyAdventureActivityTask.Id;
			dailyAdventureTaskData.CurrentProgress = dailyAdventureActivityTask.Current;
			dailyAdventureTaskData.TargetProgress = dailyAdventureActivityTask.Target;
			dailyAdventureTaskData.TaskState = ActivityDailyAdventureDefine.RewardStateResolver[dailyAdventureActivityTask.Status];
			TaskInfoMap[dailyAdventureActivityTask.Id] = dailyAdventureTaskData;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TaskId", dailyAdventureActivityTask.Id);
			buffer[1] = ("State", dailyAdventureTaskData.TaskState);
			instance.Info((ELogModule)202, (ELogAuthor)38, "[日常探险活动] 任务信息打印", (ReadOnlySpan<(string, object)>)buffer);
		}
		foreach (DailyAdventureRewardData value2 in PointRewardMap.Values)
		{
			bool hasTaken = dailyAdventureActivityData.PtRewardTaken.Contains(value2.RewardId);
			value2.RefreshState(hasTaken, ProgressPoint);
		}
	}

	private void CreatePointRewardMap(IEnumerable<int> rewardIdList)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		PointRewardMap.Clear();
		foreach (int rewardId in rewardIdList)
		{
			Nullable dailyAdventurePointConfig = ActivityDailyAdventureConfig.Instance.GetDailyAdventurePointConfig(rewardId);
			if (!dailyAdventurePointConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[日常探险活动] 积分奖励数据不存在", new ReadOnlySpan<(string, object)>(("Id", (object)rewardId)));
			}
			DailyAdventureRewardData dailyAdventureRewardData = new DailyAdventureRewardData();
			dailyAdventureRewardData.RewardId = rewardId;
			DailyAdventurePoint value = dailyAdventurePointConfig.Value;
			dailyAdventureRewardData.Point = value.NeedPt;
			PointRewardMap[rewardId] = dailyAdventureRewardData;
		}
	}

	public List<DailyAdventureRewardData> GetAllPointReward()
	{
		List<DailyAdventureRewardData> list = new List<DailyAdventureRewardData>(PointRewardMap.Values);
		list.Sort((DailyAdventureRewardData a, DailyAdventureRewardData b) => a.RewardId.CompareTo(b.RewardId));
		return list;
	}

	public List<DailyAdventureTaskData> GetAllTaskInfo()
	{
		List<DailyAdventureTaskData> list = new List<DailyAdventureTaskData>(TaskInfoMap.Values);
		list.Sort((DailyAdventureTaskData a, DailyAdventureTaskData b) =>
		{
			int num = a.TaskState.CompareTo(b.TaskState);
			return (num == 0) ? a.TaskId.CompareTo(b.TaskId) : num;
		});
		return list;
	}

	public void SetPointReward(int id, bool hasTaken)
	{
		if (PointRewardMap.TryGetValue(id, out DailyAdventureRewardData value))
		{
			value.RefreshState(hasTaken, ProgressPoint);
		}
	}

	public void SetTaskInfo(int id, ERewardState? state = null, int? currentProgress = null)
	{
		if (TaskInfoMap.TryGetValue(id, out DailyAdventureTaskData value))
		{
			if (state.HasValue)
			{
				value.TaskState = state.Value;
			}
			if (currentProgress.HasValue)
			{
				value.CurrentProgress = currentProgress.Value;
			}
		}
	}

	public int GetDefaultMapMarkId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityDailyAdventureConfig = ActivityDailyAdventureConfig.Instance.GetActivityDailyAdventureConfig(Id);
		if (!activityDailyAdventureConfig.HasValue)
		{
			return 0;
		}
		DailyAdventureActivity value = activityDailyAdventureConfig.Value;
		return value.AreaDefaultMarkId;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (IsAllPointRewardFinished())
		{
			return false;
		}
		if (!IsTaskHasReward() && !IsPointHasReward())
		{
			return IsDailyTips();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsAllPointRewardFinished();
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public bool IsTaskHasReward()
	{
		foreach (DailyAdventureTaskData value in TaskInfoMap.Values)
		{
			if (value.TaskState == ERewardState.FinishedAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPointHasReward()
	{
		foreach (DailyAdventureRewardData value in PointRewardMap.Values)
		{
			if (value.RewardState == ERewardState.FinishedAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsDailyTips()
	{
		int num = (int)TimeUtil.Instance.GetCurrentCrossDayStamp();
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0);
		return num != activityCacheData;
	}

	public void ReadDailyTips()
	{
		double currentCrossDayStamp = TimeUtil.Instance.GetCurrentCrossDayStamp();
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, (int)currentCrossDayStamp);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private bool IsAllPointRewardFinished()
	{
		foreach (DailyAdventureRewardData value in PointRewardMap.Values)
		{
			if (value.RewardState != ERewardState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}
}
