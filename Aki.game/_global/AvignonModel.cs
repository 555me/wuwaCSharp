using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class AvignonModel : ModelBase
{
	private const int AVIGNON_RED_DOT_CACHE_KEY = 100;

	private AvignonProtocolData AvignonProtocolData;

	private static AvignonModel? _Instance;

	public static AvignonModel Instance => _Instance;

	protected override bool OnInit()
	{
		AvignonProtocolData = new AvignonProtocolData();
		return true;
	}

	public void AvignonInfoUpdate(AvignonTaskNotify notify)
	{
		foreach (ActivityBaseData activityData in GetActivityDataList())
		{
			AvignonProtocolData avignonProtocolData = activityData as AvignonProtocolData;
			if (notify.ActivityTask != null)
			{
				avignonProtocolData.UpdateTask(notify.ActivityTask);
			}
			_ = notify.UnLockStepId;
			avignonProtocolData.UnlockStage(notify.UnLockStepId);
		}
		int avignonActivityId = GetAvignonActivityId();
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, avignonActivityId);
	}

	public void UpdateTaskRewardStatus(int taskId)
	{
		foreach (ActivityBaseData activityData in GetActivityDataList())
		{
			(activityData as AvignonProtocolData).TaskRewardGot(taskId);
			int avignonActivityId = GetAvignonActivityId();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, avignonActivityId);
		}
	}

	public void ReadRedDot()
	{
		int avignonActivityId = GetAvignonActivityId();
		ActivityModel.Instance.SaveActivityData(avignonActivityId, 100, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, avignonActivityId);
	}

	public void SaveNewStageFlag(int stageId)
	{
		AvignonStageInfo avignonStageInfo = GetAvignonStageInfo(stageId);
		if (avignonStageInfo != null && avignonStageInfo.HasNewStageFlag())
		{
			int avignonActivityId = GetAvignonActivityId();
			ActivityModel.Instance.SaveActivityData(avignonActivityId, stageId, 0, 0, 1);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, avignonActivityId);
		}
	}

	public bool CheckRedDot()
	{
		int avignonActivityId = GetAvignonActivityId();
		if (ActivityModel.Instance.GetActivityCacheData(avignonActivityId, 0, 100, 0, 0) == 0)
		{
			return true;
		}
		int[] avignonAllStagesId = GetAvignonAllStagesId();
		foreach (int stageId in avignonAllStagesId)
		{
			AvignonStageInfo avignonStageInfo = GetAvignonStageInfo(stageId);
			if (avignonStageInfo != null && avignonStageInfo.HasNewStageFlag())
			{
				return true;
			}
		}
		return false;
	}

	public AvignonProtocolData GetAvigonoProtocolData()
	{
		return AvignonProtocolData;
	}

	public AvignonStageInfo? GetAvignonStageInfo(int stageId)
	{
		return AvignonProtocolData?.GetStageInfo(stageId);
	}

	public int[] GetAvignonAllStagesId()
	{
		return AvignonProtocolData.GetAllStagesId();
	}

	public string GetAvignonActivityName()
	{
		return AvignonProtocolData.GetTitle();
	}

	public int GetAvignonActivityId()
	{
		return AvignonProtocolData.Id;
	}

	private List<ActivityBaseData> GetActivityDataList()
	{
		return ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)41);
	}

	public static AvignonModel GetOrCreateInstance()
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
		_Instance = new AvignonModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AvignonModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
