using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorLevelData
{
	private const int MULTI_MOTOR_LEVEL_CLICKED_KEY = 1;

	private readonly int LevelIdInternal;

	public MultiMotorLevelData? PreMultiMotorParkourLevelData;

	public readonly List<MultiMotorTaskData> TaskList = new List<MultiMotorTaskData>();

	public long UnlockTime;

	public int BestRecordTime;

	public int BestRanking;

	public int LevelId => LevelIdInternal;

	public bool IsUnLock
	{
		get
		{
			if (PreMultiMotorParkourLevelData != null && !PreMultiMotorParkourLevelData.IsPass)
			{
				return false;
			}
			return IsReachUnlockTime();
		}
	}

	public Nullable Config => MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(LevelId);

	public bool IsPass => BestRecordTime != 0;

	public bool IsFinish
	{
		get
		{
			if (TaskList.Count == 0)
			{
				return false;
			}
			return TaskList.TrueForAll((MultiMotorTaskData task) => task.IsFinished || task.IsReceived);
		}
	}

	public bool HasRewardRedDot
	{
		get
		{
			foreach (MultiMotorTaskData task in TaskList)
			{
				if (task.IsFinished)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasLevelRedDot
	{
		get
		{
			if (!IsUnLock)
			{
				return false;
			}
			int activityId = MultiMotorModel.Instance.ActivityId;
			return ActivityModel.Instance.GetActivityCacheData(activityId, 0, 1, LevelId, 0) != 1;
		}
	}

	public MultiMotorLevelData(int levelId)
	{
		LevelIdInternal = levelId;
	}

	public void RefreshByLevelInfo(OnlineMotorLevelInfo levelInfo)
	{
		BestRecordTime = levelInfo.TimeCost;
		BestRanking = levelInfo.Ranking;
	}

	public bool IsReachUnlockTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (UnlockTime == 0L)
		{
			return true;
		}
		return (double)UnlockTime < serverTime;
	}

	public void ReadLevelRedDot()
	{
		int activityId = MultiMotorModel.Instance.ActivityId;
		ActivityModel.Instance.SaveActivityData(activityId, 1, LevelId, 0, 1);
	}
}
