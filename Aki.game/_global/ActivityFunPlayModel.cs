using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

[Model(0)]
public class ActivityFunPlayModel : ModelBase
{
	private ActivityFunPlayChallengeData? CurrentChallengeData;

	private readonly Dictionary<int, ActivityFunPlayChallengeData> AllChallengeDataMap = new Dictionary<int, ActivityFunPlayChallengeData>();

	private readonly List<ActivityFunPlayChallengeData> AllChallengeDataList = new List<ActivityFunPlayChallengeData>();

	private static ActivityFunPlayModel? _Instance;

	public static ActivityFunPlayModel Instance => _Instance;

	public void CreateChallengeData(FunPlayChallengeInfo[] data, int activityId)
	{
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < data.Length; i++)
		{
			FunPlayChallengeInfo val = data[i];
			ActivityFunPlayChallengeData challengeData = GetChallengeData(val.ChallengeId);
			if (challengeData != null)
			{
				challengeData.Phrase(val);
				continue;
			}
			challengeData = new ActivityFunPlayChallengeData(activityId);
			challengeData.Phrase(val);
			challengeData.SetIndex(i);
			AllChallengeDataMap.Add(val.ChallengeId, challengeData);
			AllChallengeDataList.Add(challengeData);
		}
	}

	public ActivityFunPlayChallengeData? UpdateChallengeData(FunPlayChallengeInfo data)
	{
		if (data == null)
		{
			return null;
		}
		ActivityFunPlayChallengeData challengeData = GetChallengeData(data.ChallengeId);
		if (challengeData == null)
		{
			Log.Instance.Error((ELogModule)286, (ELogAuthor)88, "服务器下发的更新关卡信息的id不存在", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)data.ChallengeId)));
			return null;
		}
		challengeData.Phrase(data);
		return challengeData;
	}

	private List<ActivityFunPlayChallengeData> SortChallenges()
	{
		List<ActivityFunPlayChallengeData> list = new List<ActivityFunPlayChallengeData>(AllChallengeDataList);
		list.Sort((ActivityFunPlayChallengeData a, ActivityFunPlayChallengeData b) =>
		{
			bool flag = a.CheckRewardStatus((FunPlayChallengeRewardStatus)1);
			bool flag2 = b.CheckRewardStatus((FunPlayChallengeRewardStatus)1);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (flag & flag2)
			{
				int index = a.Index;
				return b.Index - index;
			}
			bool flag3 = a.CheckRewardStatus((FunPlayChallengeRewardStatus)2);
			bool flag4 = b.CheckRewardStatus((FunPlayChallengeRewardStatus)2);
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return -1;
				}
				return 1;
			}
			bool isUnlock = a.GetIsUnlock();
			bool isUnlock2 = b.GetIsUnlock();
			if (isUnlock != isUnlock2)
			{
				if (!isUnlock)
				{
					return 1;
				}
				return -1;
			}
			int challengeId = a.GetChallengeId();
			int challengeId2 = b.GetChallengeId();
			return challengeId.CompareTo(challengeId2);
		});
		return list;
	}

	public List<ActivityFunPlayChallengeData> GetAllChallengeData()
	{
		return AllChallengeDataList;
	}

	public ActivityFunPlayChallengeData? GetChallengeData(int challengeId)
	{
		AllChallengeDataMap.TryGetValue(challengeId, out ActivityFunPlayChallengeData value);
		return value;
	}

	public void SetCurrentChallengeData(int challengeId)
	{
		CurrentChallengeData = GetChallengeData(challengeId);
	}

	public ActivityFunPlayChallengeData? GetCurrentChallengeData()
	{
		return CurrentChallengeData;
	}

	public int GetDefaultSelectIndex()
	{
		List<ActivityFunPlayChallengeData> list = SortChallenges();
		if (list.Count > 0)
		{
			return list[0].Index;
		}
		return 0;
	}

	public bool GetHasInternalRedDot()
	{
		foreach (ActivityFunPlayChallengeData value in AllChallengeDataMap.Values)
		{
			if (value.GetRedPoint())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllRewardClaimed()
	{
		if (AllChallengeDataList.Count == 0)
		{
			return false;
		}
		foreach (ActivityFunPlayChallengeData allChallengeData in AllChallengeDataList)
		{
			if (!allChallengeData.CheckRewardStatus((FunPlayChallengeRewardStatus)2))
			{
				return false;
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		AllChallengeDataMap.Clear();
		AllChallengeDataList.Clear();
		return true;
	}

	public static ActivityFunPlayModel GetOrCreateInstance()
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
		_Instance = new ActivityFunPlayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityFunPlayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
