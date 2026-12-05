using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

[Model(0)]
public class LineCrossModel : ModelBase
{
	public bool CurrentChallengeFinishState;

	private static LineCrossModel? _Instance;

	public static LineCrossModel Instance => _Instance;

	public string GetProgressByActivityId(int activityId, string formatString)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			int finishChallengeNumber = lineCrossActivityData.GetFinishChallengeNumber();
			int challengeNumber = lineCrossActivityData.GetChallengeNumber();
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
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetGroupState(groupId) != ELineCrossGroupState.Lock;
		}
		return false;
	}

	public string GetGroupRewardProgress(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			int groupRewardProgress = lineCrossActivityData.GetGroupRewardProgress(groupId);
			int groupChallengeNumber = lineCrossActivityData.GetGroupChallengeNumber(groupId);
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LineCrossProgress", (string)null) ?? "", new string[2]
			{
				groupRewardProgress.ToString(),
				groupChallengeNumber.ToString()
			});
		}
		return "";
	}

	public string GetLockDescription(int activityId, int groupId)
	{
		long groupUnlockTime = GetGroupUnlockTime(activityId, groupId);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat((double)groupUnlockTime - TimeUtil.Instance.GetServerTime());
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LineCrossLock", (string)null) ?? "", new string[1] { ((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? "" });
	}

	public long GetGroupUnlockTime(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetGroupUnlockTime(groupId);
		}
		return 0L;
	}

	public int[] GetShowGroupList(int activityId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetShowGroupList();
		}
		return Array.Empty<int>();
	}

	public bool GetGroupRewardState(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetGroupHasGetReward(groupId);
		}
		return false;
	}

	public bool GetIfHiddenGroup(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetIfHiddenGroup(groupId);
		}
		return false;
	}

	public bool GetGroupIfShow(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.IfGroupShow(groupId);
		}
		return false;
	}

	public bool GetChallengeRequireFinishState(int activityId, int challengeId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetChallengeRequireFinishState(challengeId);
		}
		return false;
	}

	public ELineCrossGroupState GetGroupState(int activityId, int groupId)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetGroupState(groupId);
		}
		return ELineCrossGroupState.Normal;
	}

	public bool GetGroupRedDotState(int groupId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable lineCrossGroupByGroupId = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId);
		if (!lineCrossGroupByGroupId.HasValue)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			LineCrossGroup value = lineCrossGroupByGroupId.Value;
			if (num2 >= value.ChallengeListLength)
			{
				break;
			}
			value = lineCrossGroupByGroupId.Value;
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
		if (ActivityModel.Instance.GetActivityById(activityId) is LineCrossActivityData lineCrossActivityData)
		{
			return lineCrossActivityData.GetChallengeIfGetReward(challengeId);
		}
		return false;
	}

	public void SaveChallengeRedDotState(int activityId, int challengeId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		List<ActivityBaseData> currentShowingActivities = ActivityModel.Instance.GetCurrentShowingActivities();
		LineCrossActivityData lineCrossActivityData = null;
		foreach (ActivityBaseData item in currentShowingActivities)
		{
			if ((int)item.Type == 61 && item is LineCrossActivityData lineCrossActivityData2 && lineCrossActivityData2.CheckIfHaveChallenge(challengeId))
			{
				lineCrossActivityData = lineCrossActivityData2;
				break;
			}
		}
		if (lineCrossActivityData != null)
		{
			ActivityModel.Instance.SaveActivityData(activityId, challengeId, 0, 0, 1);
		}
	}

	public bool GetChallengeRedDotState(int challengeId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)61);
		LineCrossActivityData lineCrossActivityData = null;
		if (currentActivitiesByType.Count > 0)
		{
			lineCrossActivityData = currentActivitiesByType[0] as LineCrossActivityData;
		}
		if (lineCrossActivityData == null)
		{
			return false;
		}
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(lineCrossActivityData.Id, 0, challengeId, 0, 0);
		LineCrossChallenge value = LineCrossConfig.Instance.GetLineCrossChallengeById(challengeId).Value;
		int groupId = value.GroupId;
		bool challengeRequireFinishState = GetChallengeRequireFinishState(lineCrossActivityData.Id, challengeId);
		bool ifHiddenGroup = GetIfHiddenGroup(lineCrossActivityData.Id, groupId);
		bool groupIfShow = GetGroupIfShow(lineCrossActivityData.Id, groupId);
		if (ifHiddenGroup && !groupIfShow)
		{
			return false;
		}
		return (activityCacheData == 0 && lineCrossActivityData.GetGroupIfOverUnlockTime(groupId)) & challengeRequireFinishState;
	}

	public static LineCrossModel GetOrCreateInstance()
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
		_Instance = new LineCrossModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LineCrossModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
