using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourLevelData
{
	private MotorParkour Config;

	public MotorParkourLevelData? PreMotorParkourLevelData;

	public readonly List<MotorParkourTaskData> TaskList = new List<MotorParkourTaskData>();

	public List<MotorParkourRankData> RecordList = new List<MotorParkourRankData>();

	private MotorParkourRankData? MyRankData;

	private int BestRecordTimeInternal;

	private long UnlockTimeInterval;

	public long UnlockTime
	{
		get
		{
			return UnlockTimeInterval;
		}
		set
		{
			UnlockTimeInterval = value;
		}
	}

	public bool IsUnLock
	{
		get
		{
			if (PreMotorParkourLevelData != null && !PreMotorParkourLevelData.IsPass)
			{
				return false;
			}
			return IsReachUnlockTime();
		}
	}

	public int BestRecordTime
	{
		get
		{
			return BestRecordTimeInternal;
		}
		set
		{
			BestRecordTimeInternal = value;
			if (value != 0)
			{
				if (MyRankData == null)
				{
					string playerName = FunctionModel.Instance.GetPlayerName();
					MyRankData = new MotorParkourRankData(playerName, value, Array.Empty<float>(), isOwn: true);
				}
				else
				{
					MyRankData.Time = value;
				}
			}
		}
	}

	public bool IsPass => BestRecordTime != 0;

	public bool IsFinished
	{
		get
		{
			bool result = true;
			foreach (MotorParkourTaskData task in TaskList)
			{
				if (!task.IsReceived)
				{
					result = false;
					break;
				}
			}
			return result;
		}
	}

	public int AllTaskNum => TaskList.Count;

	public int FinishedTaskNum
	{
		get
		{
			int num = 0;
			foreach (MotorParkourTaskData task in TaskList)
			{
				if (task.IsReceived)
				{
					num++;
				}
			}
			return num;
		}
	}

	public List<MotorParkourRankData> HistoryRankList
	{
		get
		{
			List<MotorParkourRankData> list = new List<MotorParkourRankData>(RecordList);
			if (MyRankData != null)
			{
				list.Add(MyRankData);
			}
			list.Sort((MotorParkourRankData a, MotorParkourRankData b) => (!(a.Time - b.Time < 0f)) ? 1 : (-1));
			return list.GetRange(0, Math.Min(3, list.Count));
		}
	}

	public int BestRank
	{
		get
		{
			int num = HistoryRankList.FindIndex((MotorParkourRankData record) => record.IsOwn);
			if (num != -1)
			{
				return num + 1;
			}
			return 4;
		}
	}

	public bool HasLevelRedDot
	{
		get
		{
			if (!IsUnLock || IsFinished)
			{
				return false;
			}
			HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorParkourLevelClicked);
			if (player == null || !player.Contains(Id))
			{
				return true;
			}
			return false;
		}
	}

	public bool HasRewardRedDot
	{
		get
		{
			bool result = false;
			foreach (MotorParkourTaskData task in TaskList)
			{
				if (task.IsFinished)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public int Id => Config.Id;

	public string SmallBgTexture => Config.SmallBgTexture;

	public string SelectedSmallBgTexture => Config.SelectedSmallBgTexture;

	public string RaceTrackTexture => Config.RaceTrackTexture;

	public string MapTexture => Config.MapTexture;

	public string LevelName => Config.LevelName;

	public string RomanNum => Config.RomanNum;

	public Span<float> UiOffset => Config.GetUiOffsetBytes();

	public Span<float> CenterOffset => Config.GetCenterOffsetBytes();

	public float MapScale => Config.MapScale;

	public int SplineId => Config.SplineId;

	public int SplineStartIndex => Config.SplineStartIndex;

	public int SplineEndIndex => Config.SplineEndIndex;

	public int RouteTextureRotation => Config.RouteTextureRotation;

	public string RouteName => Config.RouteName;

	public int ActivityId => Config.ActivityId;

	public MotorParkourLevelData(MotorParkour config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		foreach (int item2 in config.RewardIdsIter())
		{
			MotorParkourTaskData motorParkourTaskData = new MotorParkourTaskData(item2)
			{
				LevelId = config.Id
			};
			Nullable motorParkourRecordById = MotorParkourConfig.Instance.GetMotorParkourRecordById(motorParkourTaskData.RecordId);
			if (!motorParkourRecordById.HasValue)
			{
				continue;
			}
			MotorParkourConfig instance = MotorParkourConfig.Instance;
			MotorParkourRecord value = motorParkourRecordById.Value;
			Nullable motorParkourNpcById = instance.GetMotorParkourNpcById(value.NPCId);
			if (motorParkourNpcById.HasValue)
			{
				MotorParkourNPC value2 = motorParkourNpcById.Value;
				string name = value2.Name;
				value = motorParkourRecordById.Value;
				float time = value.Record;
				value = motorParkourRecordById.Value;
				MotorParkourRankData item = new MotorParkourRankData(name, time, Array.ConvertAll(value.LapRecord(), (Converter<int, float>)((int x) => x)));
				RecordList.Add(item);
				TaskList.Add(motorParkourTaskData);
			}
		}
	}

	public void UpdateTaskStatus(IReadOnlyList<MotorParkourRewardState> taskStatusList)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < taskStatusList.Count; i++)
		{
			TaskList[i].Status = TaskStateResolver.TaskState[(ActivityTaskState)taskStatusList[i]];
		}
	}

	public bool IsReachUnlockTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (UnlockTimeInterval == 0L)
		{
			return true;
		}
		return (double)UnlockTime < serverTime;
	}

	public List<MotorParkourRankData> GetNewRankList(int newTime)
	{
		MotorParkourRankData item = new MotorParkourRankData(FunctionModel.Instance.GetPlayerName(), newTime, Array.Empty<float>(), isOwn: true);
		List<MotorParkourRankData> list = new List<MotorParkourRankData>(RecordList);
		list.Add(item);
		list.Sort((MotorParkourRankData a, MotorParkourRankData b) => (!(a.Time - b.Time < 0f)) ? 1 : (-1));
		return list.GetRange(0, Math.Min(3, list.Count));
	}

	public List<MotorParkourRankData> GetLapRankList(int lap, float playerTime)
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		MotorParkourRankData myRank = new MotorParkourRankData(playerName, playerTime, Array.Empty<float>(), isOwn: true);
		myRank.LapTime[lap - 1] = playerTime;
		List<MotorParkourRankData> list = new List<MotorParkourRankData>(RecordList);
		list.Add(myRank);
		list.Sort((MotorParkourRankData a, MotorParkourRankData b) => (!(a.LapTime[lap - 1] - b.LapTime[lap - 1] < 0f)) ? 1 : (-1));
		int num = list.FindIndex((MotorParkourRankData data) => data == myRank);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			bool isNeedShowGap = Math.Abs(num2 - num) == 1;
			list[num2].UpdateShowTimeString(lap, playerTime, isNeedShowGap);
		}
		return list.GetRange(0, Math.Min(3, list.Count));
	}

	public void ReadLevelRedDot()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorParkourLevelClicked);
		if (player != null)
		{
			player.Add(Id);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorParkourLevelClicked, player);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorParkourLevelClicked, new HashSet<int> { Id });
		}
	}

	public List<int> GetCanReceiveRewardIndex()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < TaskList.Count; i++)
		{
			if (TaskList[i].IsFinished)
			{
				list.Add(i);
			}
		}
		return list;
	}
}
