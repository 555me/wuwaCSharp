using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class ActivityRunModel : ModelBase
{
	public int CurrentSelectChallengeId;

	private int StartViewSelectIndex;

	private readonly Dictionary<int, ActivityRunData> ActivityMap = new Dictionary<int, ActivityRunData>();

	private static ActivityRunModel? _Instance;

	public static ActivityRunModel Instance => _Instance;

	public void OnReceiveMessageData(ParkourChallengeResponse data)
	{
		if (data.Challenges != null)
		{
			foreach (ParkourChallenge challenge in data.Challenges)
			{
				GetActivityRunData(challenge.ChallengeId).Phrase(challenge);
			}
		}
		if (data.OpenIds == null)
		{
			return;
		}
		foreach (int openId in data.OpenIds)
		{
			GetActivityRunData(openId).SetIsOpen(state: true);
		}
	}

	public void OnReceiveChallengeOpenNotify(ParkourChallengeOpenNotify message)
	{
		ActivityRunData activityRunData = GetActivityRunData(message.ChallengeId);
		activityRunData.SetIsOpen(message.IsOpen);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityRunData.GetActivityId());
	}

	public void OnGetChallengeReward(int challengeId, int scoreIndex)
	{
		ActivityRunData activityRunData = GetActivityRunData(challengeId);
		activityRunData.OnGetScoreReward(scoreIndex);
		int scoreIndexScore = activityRunData.GetScoreIndexScore(scoreIndex);
		EventSystem.Instance.Emit(EEventName.OnGetRunActivityReward, scoreIndexScore);
	}

	public int[] GetOpenChallengeIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ActivityRunData> item in ActivityMap)
		{
			if (item.Value.GetIsShow())
			{
				list.Add(item.Key);
			}
		}
		return list.ToArray();
	}

	public int[] GetChallengeIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ActivityRunData> item in ActivityMap)
		{
			list.Add(item.Key);
		}
		return list.ToArray();
	}

	public ActivityRunData GetActivityRunData(int id)
	{
		if (ActivityMap.TryGetValue(id, out ActivityRunData value))
		{
			return value;
		}
		return null;
	}

	public ActivityRunData CreateActivityRunData(int activityId, int id)
	{
		if (!ActivityMap.TryGetValue(id, out ActivityRunData value))
		{
			value = new ActivityRunData(activityId);
			ActivityMap[id] = value;
		}
		return value;
	}

	public int GetDefaultOpenUiChallengeIndex(ActivityBaseData baseData)
	{
		if (baseData is ActivityRun activityRun)
		{
			List<ActivityRunData> challengeDataArray = activityRun.GetChallengeDataArray();
			if (activityRun.IfAllFinish())
			{
				StartViewSelectIndex = challengeDataArray.Count - 1;
				return challengeDataArray.Count - 1;
			}
			return activityRun.GetActivityContentIndex();
		}
		return 0;
	}

	public void SetStartViewSelectIndex(int index)
	{
		StartViewSelectIndex = index;
	}

	public int GetStartViewSelectIndex()
	{
		return StartViewSelectIndex;
	}

	public ActivityRunData GetChallengeDataByMarkId(int markId)
	{
		int[] challengeIds = GetChallengeIds();
		int num = challengeIds.Length;
		if (num == 0)
		{
			return null;
		}
		int num2 = -1;
		for (int i = 0; i < num; i++)
		{
			ActivityRunData activityRunData = GetActivityRunData(challengeIds[i]);
			if (activityRunData != null && activityRunData.GetMarkId() == markId)
			{
				num2 = i;
			}
		}
		if (num2 == -1)
		{
			num2 = 0;
		}
		return GetActivityRunData(challengeIds[num2]);
	}

	public static ActivityRunModel GetOrCreateInstance()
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
		_Instance = new ActivityRunModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRunModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
