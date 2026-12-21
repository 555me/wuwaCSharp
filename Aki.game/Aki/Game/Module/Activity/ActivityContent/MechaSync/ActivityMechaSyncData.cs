using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

public class ActivityMechaSyncData : ActivityBaseData
{
	private enum EMechaSyncStorageKey
	{
		FirstOpenPage,
		NewLevelEnter,
		NewLevelSeen
	}

	private const int CacheUnread = 0;

	private const int CacheRead = 1;

	private const int CacheSectionOffset = 10000000;

	private readonly List<ConditionTask> ConditionTasks = new List<ConditionTask>();

	private readonly List<MechaSyncLevelInfo> LevelInfos = new List<MechaSyncLevelInfo>();

	private TimerHandle? UnlockRedDotTimer;

	public List<long> CurrentMechaLinkBurstBuffs = new List<long>();

	public List<long> CurrentRoleLinkBurstBuffs = new List<long>();

	public MechaSyncSettleNotify? LastSettleNotify { get; private set; }

	public float ScoreWindowEndTime { get; set; }

	public bool HasClaimableTaskReward => MechaSyncUtil.HasClaimableTaskReward(ConditionTasks);

	public bool IsAllTaskRewardTaken => MechaSyncUtil.IsAllTaskRewardTaken(Id, ConditionTasks);

	protected override void OnInit(ActivityData data)
	{
		InitActivityInfo(data);
		ScheduleNextUnlockRedDotTimer();
	}

	protected override void PhraseEx(ActivityData data)
	{
		MergeActivityInfo(data);
		ScheduleNextUnlockRedDotTimer();
	}

	protected override void OnActivityClose()
	{
		StopUnlockRedDotTimer();
	}

	protected override void OnRemoveEvents()
	{
		StopUnlockRedDotTimer();
	}

	private void InitActivityInfo(ActivityData data)
	{
		MechaSyncActivityInfo mechaSyncActivityInfo = data.MechaSyncActivityInfo;
		if (mechaSyncActivityInfo != null)
		{
			ConditionTasks.Clear();
			ConditionTasks.AddRange((IEnumerable<ConditionTask>)mechaSyncActivityInfo.ConditionTasks);
			LevelInfos.Clear();
			LevelInfos.AddRange((IEnumerable<MechaSyncLevelInfo>)mechaSyncActivityInfo.LevelInfos);
		}
	}

	private void MergeActivityInfo(ActivityData data)
	{
		MechaSyncActivityInfo mechaSyncActivityInfo = data.MechaSyncActivityInfo;
		if (mechaSyncActivityInfo != null)
		{
			MergeConditionTasks((IEnumerable<ConditionTask>)mechaSyncActivityInfo.ConditionTasks);
			MergeLevelInfos((IEnumerable<MechaSyncLevelInfo>)mechaSyncActivityInfo.LevelInfos);
		}
	}

	private void MergeConditionTasks(IEnumerable<ConditionTask> tasks)
	{
		foreach (ConditionTask newTask in tasks)
		{
			int num = ConditionTasks.FindIndex((ConditionTask task) => task.Id == newTask.Id);
			if (num >= 0)
			{
				ConditionTasks[num] = newTask;
			}
			else
			{
				ConditionTasks.Add(newTask);
			}
		}
	}

	private void MergeLevelInfos(IEnumerable<MechaSyncLevelInfo> levelInfos)
	{
		foreach (MechaSyncLevelInfo newInfo in levelInfos)
		{
			int num = LevelInfos.FindIndex((MechaSyncLevelInfo info) => info.LevelId == newInfo.LevelId);
			if (num >= 0)
			{
				LevelInfos[num] = newInfo;
			}
			else
			{
				LevelInfos.Add(newInfo);
			}
		}
	}

	public IReadOnlyList<ConditionTask> GetConditionTasks()
	{
		return ConditionTasks;
	}

	public IReadOnlyList<MechaSyncLevelInfo> GetLevelInfos()
	{
		return LevelInfos;
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsAllTaskRewardTaken;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!HasFirstOpenPageRedDot() && !HasUnseenLevelRedDot())
		{
			return HasContentRedDot();
		}
		return true;
	}

	private static int GetLocalCacheKey(EMechaSyncStorageKey section, int entityId = 0)
	{
		return (int)section * 10000000 + entityId;
	}

	public bool HasFirstOpenPageRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, GetLocalCacheKey(EMechaSyncStorageKey.FirstOpenPage)) == 0;
	}

	public bool HasContentRedDot()
	{
		return HasClaimableTaskReward;
	}

	public bool HasNewLevelRedDot(int levelId)
	{
		MechaSyncLevelInfo levelInfo = GetLevelInfo(levelId);
		if (levelInfo == null || !MechaSyncUtil.IsLevelUnlockedNotPassed(levelInfo))
		{
			return false;
		}
		return IsNewLevelUnread(levelId);
	}

	public bool HasAnyNewLevelRedDot()
	{
		foreach (MechaSyncLevelInfo levelInfo in LevelInfos)
		{
			if (HasNewLevelRedDot(levelInfo.LevelId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasUnseenLevelRedDot()
	{
		foreach (MechaSyncLevelInfo levelInfo in LevelInfos)
		{
			if (MechaSyncUtil.IsLevelUnlockedNotPassed(levelInfo) && GetNewLevelSeenState(levelInfo.LevelId) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void SetFirstOpenPageRedDot(bool hasRedDot)
	{
		ActivityModel.Instance.SaveActivityDataByKey(Id, GetLocalCacheKey(EMechaSyncStorageKey.FirstOpenPage), (!hasRedDot) ? 1 : 0);
		if (!hasRedDot)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public ConditionTask? GetConditionTask(int taskId)
	{
		foreach (ConditionTask conditionTask in ConditionTasks)
		{
			if (conditionTask.Id == taskId)
			{
				return conditionTask;
			}
		}
		return null;
	}

	public List<int> GetClaimableTaskIds()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		List<int> list = new List<int>();
		foreach (ConditionTask conditionTask in ConditionTasks)
		{
			if ((int)conditionTask.Status == 1)
			{
				list.Add(conditionTask.Id);
			}
		}
		return list;
	}

	public void UpdateConditionTasks(IReadOnlyList<ConditionTask> tasks)
	{
		MergeConditionTasks(tasks);
		EventSystem.Instance.Emit(EEventName.MechaSyncTaskInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void SetTasksTaken(IReadOnlyList<int> taskIds)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		bool flag = false;
		foreach (int taskId in taskIds)
		{
			ConditionTask conditionTask = GetConditionTask(taskId);
			if (conditionTask != null && (int)conditionTask.Status != 2)
			{
				conditionTask.Status = (ConditionTaskState)2;
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.MechaSyncTaskInfoUpdate);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public MechaSyncLevelInfo? GetLevelInfo(int levelId)
	{
		foreach (MechaSyncLevelInfo levelInfo in LevelInfos)
		{
			if (levelInfo.LevelId == levelId)
			{
				return levelInfo;
			}
		}
		return null;
	}

	public MechaSyncLevelState GetLevelState(int levelId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		MechaSyncLevelInfo? levelInfo = GetLevelInfo(levelId);
		if (levelInfo == null)
		{
			return (MechaSyncLevelState)0;
		}
		return levelInfo.State;
	}

	public int GetLevelBestScore(int levelId)
	{
		MechaSyncLevelInfo? levelInfo = GetLevelInfo(levelId);
		if (levelInfo == null)
		{
			return 0;
		}
		return levelInfo.BestScore;
	}

	public int GetNewLevelEnterState(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, GetLocalCacheKey(EMechaSyncStorageKey.NewLevelEnter, levelId));
	}

	public void SetNewLevelEnterState(int levelId, bool isRead)
	{
		int num = (isRead ? 1 : 0);
		int newLevelEnterState = GetNewLevelEnterState(levelId);
		if (num != newLevelEnterState)
		{
			ActivityModel.Instance.SaveActivityDataByKey(Id, GetLocalCacheKey(EMechaSyncStorageKey.NewLevelEnter, levelId), num);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public int GetNewLevelSeenState(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, GetLocalCacheKey(EMechaSyncStorageKey.NewLevelSeen, levelId));
	}

	public void SetNewLevelSeenState(int levelId, bool isSeen)
	{
		int num = (isSeen ? 1 : 0);
		int newLevelSeenState = GetNewLevelSeenState(levelId);
		if (num != newLevelSeenState)
		{
			ActivityModel.Instance.SaveActivityDataByKey(Id, GetLocalCacheKey(EMechaSyncStorageKey.NewLevelSeen, levelId), num);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public bool IsLevelUnlocked(int levelId)
	{
		MechaSyncLevelInfo levelInfo = GetLevelInfo(levelId);
		if (levelInfo != null)
		{
			return !MechaSyncUtil.IsLevelLocked(levelInfo);
		}
		return false;
	}

	private bool IsNewLevelUnread(int levelId)
	{
		return GetNewLevelEnterState(levelId) == 0;
	}

	public void UpdateLevelInfos(IReadOnlyList<MechaSyncLevelInfo> levelInfos)
	{
		MergeLevelInfos(levelInfos);
		ScheduleNextUnlockRedDotTimer();
		EventSystem.Instance.Emit(EEventName.MechaSyncLevelInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private void ScheduleNextUnlockRedDotTimer()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		StopUnlockRedDotTimer();
		if (!CheckIfInOpenTime() || !IsUnLock() || IsHiddenByConfig())
		{
			return;
		}
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		double num = double.MaxValue;
		foreach (MechaSyncLevelInfo levelInfo in LevelInfos)
		{
			if (!MechaSyncUtil.IsLevelPassed(levelInfo) && (int)levelInfo.State != 0)
			{
				double num2 = (double)levelInfo.UnlockTime - serverTimeStamp;
				if (num2 > 0.0 && num2 < num)
				{
					num = num2;
				}
			}
		}
		if (num != double.MaxValue)
		{
			UnlockRedDotTimer = TimerSystem.RealTimeInstance.EmitOnTime((TTimerAction)OnUnlockRedDotTimer, TimerSystem.RealTimeInstance.Now + num + 20.0, (Stat)null, "MechaSyncLevelUnlockRedDot", false, 1f);
		}
	}

	private void OnUnlockRedDotTimer(float _)
	{
		UnlockRedDotTimer = null;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		ScheduleNextUnlockRedDotTimer();
	}

	private void StopUnlockRedDotTimer()
	{
		if (UnlockRedDotTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(UnlockRedDotTimer);
			UnlockRedDotTimer = null;
		}
	}

	public void OnTaskInfoUpdateNotify(MechaSyncTaskInfoUpdateNotify notify)
	{
		UpdateConditionTasks((IReadOnlyList<ConditionTask>)notify.ConditionTasks);
	}

	public void OnLevelInfoUpdateNotify(MechaSyncLevelInfoUpdateNotify notify)
	{
		UpdateLevelInfos((IReadOnlyList<MechaSyncLevelInfo>)notify.LevelInfos);
	}

	public void OnSettleNotify(MechaSyncSettleNotify notify)
	{
		LastSettleNotify = notify;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}
}
