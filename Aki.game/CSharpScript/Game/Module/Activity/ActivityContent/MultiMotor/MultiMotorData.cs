using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorData : ActivityBaseData
{
	public readonly Dictionary<int, MultiMotorLevelData> LevelDataMap = new Dictionary<int, MultiMotorLevelData>();

	public readonly Dictionary<int, int> LevelBattleRankMap = new Dictionary<int, int>();

	public readonly Dictionary<int, MultiMotorTaskData> TaskDataMap = new Dictionary<int, MultiMotorTaskData>();

	public int TotalLevelCount => LevelDataMap.Count;

	public int FinishedLevelCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, MultiMotorLevelData> item in LevelDataMap)
			{
				if (item.Value.IsPass)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool HasGlobalRewardRedDot
	{
		get
		{
			foreach (MultiMotorTaskData globalTask in GetGlobalTaskList())
			{
				if (globalTask.IsFinished)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasAnyRewardRedDot
	{
		get
		{
			foreach (KeyValuePair<int, MultiMotorLevelData> item in LevelDataMap)
			{
				if (item.Value.HasRewardRedDot)
				{
					return true;
				}
			}
			return HasGlobalRewardRedDot;
		}
	}

	public bool HasAnyLevelRedDot
	{
		get
		{
			foreach (KeyValuePair<int, MultiMotorLevelData> item in LevelDataMap)
			{
				if (item.Value.HasLevelRedDot)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		OnlineMotorActivityData onlineMotorActivityData = data.OnlineMotorActivityData;
		RepeatedField<OnlineMotorLevelInfo> levelInfoList = ((onlineMotorActivityData != null) ? onlineMotorActivityData.OnlineMotorLevelInfos : null) ?? new RepeatedField<OnlineMotorLevelInfo>();
		InitLevelData((IEnumerable<OnlineMotorLevelInfo>)levelInfoList);
		RepeatedField<OnlineMotorLevelUnLockTime> unlockTimes = ((onlineMotorActivityData != null) ? onlineMotorActivityData.UnLocks : null) ?? new RepeatedField<OnlineMotorLevelUnLockTime>();
		InitLevelUnlockTime((IEnumerable<OnlineMotorLevelUnLockTime>)unlockTimes);
		RepeatedField<OnlineMotorTask> levelTaskList = ((onlineMotorActivityData != null) ? onlineMotorActivityData.LevelTasks : null) ?? new RepeatedField<OnlineMotorTask>();
		RepeatedField<OnlineMotorTask> globalTaskList = ((onlineMotorActivityData != null) ? onlineMotorActivityData.GlobalTasks : null) ?? new RepeatedField<OnlineMotorTask>();
		InitTaskData((IEnumerable<OnlineMotorTask>)levelTaskList, (IEnumerable<OnlineMotorTask>)globalTaskList);
		MultiMotorController.Instance?.OnMultiMotorDataInit();
	}

	private void InitLevelData(IEnumerable<OnlineMotorLevelInfo> levelInfoList)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, OnlineMotorLevelInfo> dictionary = new Dictionary<int, OnlineMotorLevelInfo>();
		foreach (OnlineMotorLevelInfo levelInfo in levelInfoList)
		{
			dictionary[levelInfo.LevelId] = levelInfo;
		}
		IReadOnlyList<OnlineMotorLevel> allMotorMultiParkourLevel = MultiMotorConfig.Instance.GetAllMotorMultiParkourLevel();
		foreach (OnlineMotorLevel item in allMotorMultiParkourLevel ?? new List<OnlineMotorLevel>())
		{
			OnlineMotorLevel current2 = item;
			MultiMotorLevelData multiMotorLevelData = new MultiMotorLevelData(current2.Id);
			if (dictionary.TryGetValue(current2.Id, out var value))
			{
				multiMotorLevelData.RefreshByLevelInfo(value);
			}
			LevelDataMap[current2.Id] = multiMotorLevelData;
		}
		foreach (KeyValuePair<int, MultiMotorLevelData> item2 in LevelDataMap)
		{
			MultiMotorLevelData value2 = item2.Value;
			Nullable motorMultiParkourLevelById = MultiMotorConfig.Instance.GetMotorMultiParkourLevelById(value2.LevelId);
			if (motorMultiParkourLevelById.HasValue)
			{
				OnlineMotorLevel value3 = motorMultiParkourLevelById.Value;
				if (value3.PreLevel != 0)
				{
					Dictionary<int, MultiMotorLevelData> levelDataMap = LevelDataMap;
					value3 = motorMultiParkourLevelById.Value;
					levelDataMap.TryGetValue(value3.PreLevel, out value2.PreMultiMotorParkourLevelData);
				}
			}
		}
	}

	private void InitTaskData(IEnumerable<OnlineMotorTask> levelTaskList, IEnumerable<OnlineMotorTask> globalTaskList)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		foreach (OnlineMotorTask levelTask in levelTaskList)
		{
			MultiMotorTaskData multiMotorTaskData = new MultiMotorTaskData(levelTask.TaskId);
			Nullable motorLevelTaskByTaskId = MultiMotorConfig.Instance.GetMotorLevelTaskByTaskId(levelTask.TaskId);
			int levelId;
			if (!motorLevelTaskByTaskId.HasValue)
			{
				levelId = 0;
			}
			else
			{
				OnlineMotorLevelTask valueOrDefault = motorLevelTaskByTaskId.GetValueOrDefault();
				levelId = valueOrDefault.LevelId;
			}
			multiMotorTaskData.LevelId = levelId;
			multiMotorTaskData.RefreshByTaskInfo(levelTask);
			TaskDataMap[levelTask.TaskId] = multiMotorTaskData;
		}
		foreach (OnlineMotorTask globalTask in globalTaskList)
		{
			MultiMotorTaskData multiMotorTaskData2 = new MultiMotorTaskData(globalTask.TaskId);
			multiMotorTaskData2.LevelId = -1;
			multiMotorTaskData2.RefreshByTaskInfo(globalTask);
			TaskDataMap[-globalTask.TaskId] = multiMotorTaskData2;
		}
		foreach (KeyValuePair<int, MultiMotorTaskData> item in TaskDataMap)
		{
			MultiMotorTaskData value = item.Value;
			if (!value.IsGlobalTask && LevelDataMap.TryGetValue(value.LevelId, out MultiMotorLevelData value2))
			{
				value2.TaskList.Add(value);
			}
		}
	}

	private void InitLevelUnlockTime(IEnumerable<OnlineMotorLevelUnLockTime> unlockTimes)
	{
		Dictionary<int, long> dictionary = new Dictionary<int, long>();
		foreach (OnlineMotorLevelUnLockTime unlockTime in unlockTimes)
		{
			dictionary[unlockTime.LevelId] = unlockTime.UnLockTime;
		}
		foreach (KeyValuePair<int, MultiMotorLevelData> item in LevelDataMap)
		{
			if (dictionary.TryGetValue(item.Key, out var value))
			{
				item.Value.UnlockTime = value;
			}
		}
	}

	public void InitLevelRankData()
	{
		LevelBattleRankMap.Clear();
		foreach (OnlineTeamData team in OnlineModel.Instance.GetTeamList())
		{
			LevelBattleRankMap[team.PlayerId] = 0;
		}
	}

	public List<MultiMotorLevelData> GetLevelDataList()
	{
		return new List<MultiMotorLevelData>(LevelDataMap.Values);
	}

	public List<MultiMotorTaskData> GetGlobalTaskList()
	{
		List<MultiMotorTaskData> list = new List<MultiMotorTaskData>();
		foreach (KeyValuePair<int, MultiMotorTaskData> item in TaskDataMap)
		{
			if (item.Value.IsGlobalTask)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public override bool GetExDataRedPointShowState()
	{
		return HasAnyRewardRedDot;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (TaskDataMap.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, MultiMotorTaskData> item in TaskDataMap)
		{
			if (!item.Value.IsReceived)
			{
				return false;
			}
		}
		return true;
	}
}
