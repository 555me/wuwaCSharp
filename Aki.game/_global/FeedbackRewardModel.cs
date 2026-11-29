using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

[Model(0)]
public class FeedbackRewardModel : ModelBase
{
	private readonly Dictionary<int, EFeedbackRewardState> FeedbackRewardStateMap = new Dictionary<int, EFeedbackRewardState>();

	private readonly Dictionary<int, int> FeedbackTaskMap = new Dictionary<int, int>();

	public int MaxShowScore;

	public int CurrentPointCount;

	public int CurrentLoginDayCount;

	private static FeedbackRewardModel? _Instance;

	public static FeedbackRewardModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		foreach (GivebackScoreReward item in FeedbackRewardConfig.Instance.GetGivebackScoreRewardAll() ?? new List<GivebackScoreReward>())
		{
			GivebackScoreReward current = item;
			FeedbackRewardStateMap.Add(current.Id, EFeedbackRewardState.UnFinish);
		}
		foreach (GivebackTask item2 in FeedbackRewardConfig.Instance.GetGivebackTaskAll() ?? new List<GivebackTask>())
		{
			GivebackTask current2 = item2;
			FeedbackTaskMap.Add(current2.TaskId, 0);
		}
		MaxShowScore = ConfigCommonParamById.GetIntConfig("FeedbackRewardMaxScore").GetValueOrDefault();
		return true;
	}

	public List<int> GetAllRewardList()
	{
		return new List<int>(FeedbackRewardStateMap.Keys);
	}

	public EFeedbackRewardState GetFeedbackRewardState(int id)
	{
		if (FeedbackRewardStateMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return EFeedbackRewardState.UnFinish;
	}

	public int GetFeedbackTaskCurrentPoint(int id)
	{
		if (FeedbackTaskMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return 0;
	}

	public List<int> GetFeedbackTaskList()
	{
		return new List<int>(FeedbackTaskMap.Keys);
	}

	public List<int> GetFeedbackRewardCanClaim()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, EFeedbackRewardState> item in FeedbackRewardStateMap)
		{
			if (item.Value == EFeedbackRewardState.Finish)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public void RefreshFeedBackRewardMapState(int[] haveGetRewardIds)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, EFeedbackRewardState> item in FeedbackRewardStateMap)
		{
			int key = item.Key;
			if (new List<int>(haveGetRewardIds).Contains(key))
			{
				FeedbackRewardStateMap[key] = EFeedbackRewardState.Claimed;
				continue;
			}
			GivebackScoreReward value = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(key).Value;
			if (value.Target <= CurrentPointCount)
			{
				FeedbackRewardStateMap[key] = EFeedbackRewardState.Finish;
			}
		}
	}

	public void RefreshFeedBackTask(IReadOnlyList<GivebackTaskPb> tasks)
	{
		foreach (GivebackTaskPb task in tasks)
		{
			if (FeedbackTaskMap.ContainsKey(task.Id))
			{
				FeedbackTaskMap[task.Id] = task.Score;
			}
			else
			{
				FeedbackTaskMap.Add(task.Id, task.Score);
			}
		}
	}

	public List<int> GetCanFinishRewardId()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, EFeedbackRewardState> item in FeedbackRewardStateMap)
		{
			if (item.Value == EFeedbackRewardState.Finish)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public bool CheckRedDot()
	{
		foreach (KeyValuePair<int, EFeedbackRewardState> item in FeedbackRewardStateMap)
		{
			if (item.Value == EFeedbackRewardState.Finish)
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxFinishRewardId()
	{
		int num = 0;
		foreach (KeyValuePair<int, EFeedbackRewardState> item in FeedbackRewardStateMap)
		{
			if (item.Value == EFeedbackRewardState.Finish && num < item.Key)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public List<int> GetCanClaimRewardIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, EFeedbackRewardState> item in FeedbackRewardStateMap)
		{
			if (item.Value == EFeedbackRewardState.Finish)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public static FeedbackRewardModel GetOrCreateInstance()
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
		_Instance = new FeedbackRewardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FeedbackRewardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
