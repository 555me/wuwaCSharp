using System;
using System.Collections.Generic;
using Aki.Config;

[Model(0)]
public class LifePointDrawModel : ModelBase
{
	public bool CurrentChallengeFinishState;

	private static LifePointDrawModel? _Instance;

	public static LifePointDrawModel Instance => _Instance;

	public string GetProgressByActivityId(int activityId, string formatString)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			int finishChallengeNumber = lifePointDrawActivityData.GetFinishChallengeNumber();
			int challengeNumber = lifePointDrawActivityData.GetChallengeNumber();
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(formatString, (string)null) ?? "", new string[2]
			{
				finishChallengeNumber.ToString(),
				challengeNumber.ToString()
			});
		}
		return "";
	}

	public bool GetGroupUnlockState(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetGroupIfOverUnlockTime(groupId);
		}
		return false;
	}

	public long GetGroupUnlockTime(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetGroupUnlockTime(groupId);
		}
		return 0L;
	}

	public bool GetGroupRewardState(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetGroupHasGetReward(groupId);
		}
		return false;
	}

	public string GetGroupRewardProgress(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			int groupRewardProgress = lifePointDrawActivityData.GetGroupRewardProgress(groupId);
			int groupChallengeNumber = lifePointDrawActivityData.GetGroupChallengeNumber(groupId);
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Colorful_Challenge_Progress", (string)null) ?? "", new string[2]
			{
				groupRewardProgress.ToString(),
				groupChallengeNumber.ToString()
			});
		}
		return "";
	}

	public bool GetGroupRedDotState(int groupId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable lifePointGroupByGroupId = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId);
		if (!lifePointGroupByGroupId.HasValue)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			LifePointGroup value = lifePointGroupByGroupId.Value;
			if (num2 >= value.ChallengeListLength)
			{
				break;
			}
			value = lifePointGroupByGroupId.Value;
			int challengeId = value.ChallengeList(num);
			if (GetChallengeRedDotState(challengeId))
			{
				return true;
			}
			num++;
		}
		return false;
	}

	public bool GetChallengeFinishState(int activityId, int challengeId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetChallengeIfGetReward(challengeId);
		}
		return false;
	}

	public bool GetChallengeRequireFinishState(int activityId, int challengeId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LifePointDrawActivityData lifePointDrawActivityData)
		{
			return lifePointDrawActivityData.GetChallengeRequireFinishState(challengeId);
		}
		return false;
	}

	public bool GetChallengeRedDotState(int challengeId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityBaseData> currentShowingActivities = ActivityModel.Instance.GetCurrentShowingActivities();
		LifePointDrawActivityData lifePointDrawActivityData = null;
		foreach (ActivityBaseData item in currentShowingActivities)
		{
			if ((int)item.Type == 56)
			{
				LifePointDrawActivityData lifePointDrawActivityData2 = item as LifePointDrawActivityData;
				if (lifePointDrawActivityData2.CheckIfHaveChallenge(challengeId))
				{
					lifePointDrawActivityData = lifePointDrawActivityData2;
					break;
				}
			}
		}
		if (lifePointDrawActivityData == null)
		{
			return false;
		}
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(lifePointDrawActivityData.Id, 0, challengeId, 0, 0);
		LifePointChallenge value = LifePointDrawConfig.Instance.GetLifePointChallengeById(challengeId).Value;
		int groupId = value.GroupId;
		bool challengeRequireFinishState = GetChallengeRequireFinishState(lifePointDrawActivityData.Id, challengeId);
		return (activityCacheData == 0 && lifePointDrawActivityData.GetGroupIfOverUnlockTime(groupId)) & challengeRequireFinishState;
	}

	public void SaveChallengeRedDotState(int activityId, int challengeId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		List<ActivityBaseData> currentShowingActivities = ActivityModel.Instance.GetCurrentShowingActivities();
		LifePointDrawActivityData lifePointDrawActivityData = null;
		foreach (ActivityBaseData item in currentShowingActivities)
		{
			if ((int)item.Type == 56)
			{
				LifePointDrawActivityData lifePointDrawActivityData2 = item as LifePointDrawActivityData;
				if (lifePointDrawActivityData2.CheckIfHaveChallenge(challengeId))
				{
					lifePointDrawActivityData = lifePointDrawActivityData2;
					break;
				}
			}
		}
		if (lifePointDrawActivityData != null)
		{
			ActivityModel.Instance.SaveActivityData(activityId, challengeId, 0, 0, 1);
		}
	}

	public static LifePointDrawModel GetOrCreateInstance()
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
		_Instance = new LifePointDrawModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LifePointDrawModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
