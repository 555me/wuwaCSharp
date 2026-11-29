using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

[Model(0)]
public class WeeklyChallengeModel : ModelBase
{
	private int ConfigId;

	private long BeginTime;

	private long EndTime;

	private List<int> ClaimedScoreTaskIds = new List<int>();

	private int WorldLevel;

	private int LastInitWorldLevel = -1;

	private int CurrentScore;

	private int ScoreMax;

	private readonly Dictionary<int, DailyActivityDefine.IActivityGoalData> ScoreGoalMap = new Dictionary<int, DailyActivityDefine.IActivityGoalData>();

	private readonly Dictionary<int, WeeklyPlayData> WeeklyPlayDataMap = new Dictionary<int, WeeklyPlayData>();

	private static WeeklyChallengeModel? _Instance;

	public int WeeklyConfigId => ConfigId;

	public List<int> WeeklyPlayIds => new List<int>(WeeklyPlayDataMap.Keys);

	public long WeeklyBeginTime => BeginTime;

	public long WeeklyEndTime => EndTime;

	public int WeeklyCurrentScore => CurrentScore;

	public List<int> WeeklyClaimedScoreTaskIds => ClaimedScoreTaskIds;

	public int WeeklyWorldLevel => WorldLevel;

	public int WeeklyMaxScore => ScoreMax;

	public IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> WeeklyGoalMap => ScoreGoalMap;

	public static WeeklyChallengeModel Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		return true;
	}

	public void RefreshData(WeeklyFrameworkInfo info)
	{
		ConfigId = info.ConfigId;
		BeginTime = info.BeginTime;
		EndTime = info.EndTime;
		ClaimedScoreTaskIds = new List<int>((IEnumerable<int>)info.ScoreTasks);
		WorldLevel = info.WorldLevel;
		RefreshWeeklyPlayData(info.WeeklyPlayDatas);
		InitGoalData();
		RefreshGoalMapClaimedState();
		RefreshCurrentScore();
		ReportEndTimeRefreshLogEvent();
		EventSystem.Instance.Emit(EEventName.WeeklyChallengeRefresh);
	}

	public void InitGoalData()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreGoalMap.Count == 0 || LastInitWorldLevel != WorldLevel)
		{
			ScoreGoalMap.Clear();
			IReadOnlyList<WeeklyFrameAward> readOnlyList = WeeklyChallengeConfig.Instance?.GetAllScoreRewardTasks();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				return;
			}
			foreach (WeeklyFrameAward item in readOnlyList)
			{
				WeeklyFrameAward current = item;
				List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(current.DropId, WorldLevel);
				ActivityGoalData value = new ActivityGoalData
				{
					Id = current.Id,
					Goal = current.Score,
					Rewards = exchangeRewardPreviewRewardList,
					Achieved = false,
					State = EDailyActiveState.Unfinished
				};
				ScoreGoalMap[current.Id] = value;
			}
			WeeklyFrameAward val = readOnlyList[readOnlyList.Count - 1];
			ScoreMax = val.Score;
			LastInitWorldLevel = WorldLevel;
			return;
		}
		foreach (DailyActivityDefine.IActivityGoalData value2 in ScoreGoalMap.Values)
		{
			value2.Achieved = false;
			value2.State = EDailyActiveState.Unfinished;
		}
	}

	private void RefreshGoalMapClaimedState()
	{
		foreach (DailyActivityDefine.IActivityGoalData value in ScoreGoalMap.Values)
		{
			value.State = GetGoalState(isClaimed: value.Achieved = ClaimedScoreTaskIds.Contains(value.Id), goalScore: value.Goal);
		}
	}

	public EDailyActiveState GetGoalState(int goalScore, bool isClaimed)
	{
		if (isClaimed)
		{
			return EDailyActiveState.FinishedAndTaken;
		}
		if (CurrentScore >= goalScore)
		{
			return EDailyActiveState.FinishedAndNotTaken;
		}
		return EDailyActiveState.Unfinished;
	}

	public List<int> GetCanRewardIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in ScoreGoalMap)
		{
			if (item.Value.State == EDailyActiveState.FinishedAndNotTaken)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	private void RefreshWeeklyPlayData(RepeatedField<WeeklyPlayData> dataList)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		WeeklyPlayDataMap.Clear();
		foreach (WeeklyPlayData data in dataList)
		{
			WeeklyPlayDataMap[data.Id] = new WeeklyPlayData
			{
				PlayId = data.Id,
				Type = data.Type,
				HasRecord = CheckIsSaved(data)
			};
		}
	}

	public WeeklyPlayData? GetWeeklyPlayData(int playId)
	{
		return WeeklyPlayDataMap.GetValueOrDefault(playId);
	}

	private bool CheckIsSaved(WeeklyPlayData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		ActivityType type = data.Type;
		if ((int)type != 36)
		{
			if ((int)type == 55)
			{
				if (data.FloroFarmPlayData != null)
				{
					return data.FloroFarmPlayData.HasRecord;
				}
				return false;
			}
			return false;
		}
		if (data.RogueWeeklyPlayData != null)
		{
			return data.RogueWeeklyPlayData.HasRecord;
		}
		return false;
	}

	public List<TItem> GetRewardById(int id)
	{
		if (!ScoreGoalMap.TryGetValue(id, out DailyActivityDefine.IActivityGoalData value))
		{
			return new List<TItem>();
		}
		return value.Rewards;
	}

	private int GetScoreId()
	{
		return ConfigCommonParamById.GetIntConfig("WeeklyChallengeScoreId").GetValueOrDefault();
	}

	public string GetWeeklyScoreStr()
	{
		return $"{CurrentScore}/{ScoreMax}";
	}

	public void RefreshCurrentScore()
	{
		int scoreId = GetScoreId();
		if (scoreId <= 0)
		{
			return;
		}
		CurrentScore = InventoryModel.Instance?.GetItemCountByConfigId(scoreId) ?? 0;
		foreach (DailyActivityDefine.IActivityGoalData value in ScoreGoalMap.Values)
		{
			if (!value.Achieved)
			{
				value.State = GetGoalState(value.Goal, isClaimed: false);
			}
		}
		EventSystem.Instance.Emit(EEventName.WeeklyChallengeScoreChanged);
	}

	public void OnScoreTasksClaimed(List<int> taskIds)
	{
		foreach (int taskId in taskIds)
		{
			if (!ClaimedScoreTaskIds.Contains(taskId))
			{
				ClaimedScoreTaskIds.Add(taskId);
			}
			if (ScoreGoalMap.TryGetValue(taskId, out DailyActivityDefine.IActivityGoalData value))
			{
				value.Achieved = true;
				value.State = EDailyActiveState.FinishedAndTaken;
			}
		}
		EventSystem.Instance.Emit(EEventName.WeeklyChallengeRewardStateChanged);
	}

	public bool IsScoreTaskClaimed(int taskId)
	{
		return ClaimedScoreTaskIds.Contains(taskId);
	}

	public bool CheckIsRewardWaitTake()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigId == 0)
		{
			return false;
		}
		IReadOnlyList<WeeklyFrameAward> readOnlyList = WeeklyChallengeConfig.Instance?.GetAllScoreRewardTasks();
		if (readOnlyList == null)
		{
			return false;
		}
		foreach (WeeklyFrameAward item in readOnlyList)
		{
			WeeklyFrameAward current = item;
			if (CurrentScore >= current.Score && !IsScoreTaskClaimed(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsFinish()
	{
		if (ConfigId == 0 || ScoreMax <= 0)
		{
			return true;
		}
		return CurrentScore >= ScoreMax;
	}

	public int GetLastNotTaken()
	{
		int result = 0;
		List<int> list = new List<int>(ScoreGoalMap.Keys);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (ScoreGoalMap.TryGetValue(list[num], out DailyActivityDefine.IActivityGoalData value) && value.State == EDailyActiveState.FinishedAndNotTaken)
			{
				result = num + 1;
				break;
			}
		}
		return result;
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		if (configId == GetScoreId())
		{
			RefreshCurrentScore();
		}
	}

	public void ReportEndTimeRefreshLogEvent()
	{
		int? weeklyChallengeRefreshTime = DailyActivityModel.Instance.GetWeeklyChallengeRefreshTime();
		int num = (int)WeeklyEndTime;
		if (num != weeklyChallengeRefreshTime)
		{
			WeeklyChallengeEndTimeRefreshLogEvent weeklyChallengeEndTimeRefreshLogEvent = new WeeklyChallengeEndTimeRefreshLogEvent();
			weeklyChallengeEndTimeRefreshLogEvent.i_season_id = WeeklyConfigId;
			LogReportController.Instance.LogReport(weeklyChallengeEndTimeRefreshLogEvent);
			DailyActivityModel.Instance.SetWeeklyChallengeRefreshTime(num);
		}
	}

	public static WeeklyChallengeModel GetOrCreateInstance()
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
		_Instance = new WeeklyChallengeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeeklyChallengeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
