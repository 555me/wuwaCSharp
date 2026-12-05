using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityCorniceMeetingLevelEntryData
{
	public int LevelPlayId;

	public int MaxScore;

	public int RemainTime;

	public long UnlockTime;

	public int CurrentScore;

	public Dictionary<int, bool> RewardedMap = new Dictionary<int, bool>();

	public ActivityCorniceMeetingLevelEntryData(CorniceLevelPlayEnrty data, int playId)
	{
		LevelPlayId = playId;
		MaxScore = data.MaxScore;
		RemainTime = data.RemainingTime;
		UnlockTime = data.UnlockTime;
		foreach (int getRewardScoreIndex in data.GetRewardScoreIndexList)
		{
			RewardedMap[getRewardScoreIndex] = true;
		}
	}

	public bool IsUnlock()
	{
		if (UnlockTime != 0L)
		{
			return TimeUtil.Instance.GetServerTimeStamp() >= (double)UnlockTime;
		}
		return UnlockTime == 0;
	}

	public bool IsRewarded(int score)
	{
		return RewardedMap.ContainsKey(score);
	}

	public bool IsAllFinished()
	{
		return MaxScore >= GetMaxScoreConfig();
	}

	public void UpdateData(CorniceLevelPlayEnrty data)
	{
		MaxScore = data.MaxScore;
		UnlockTime = data.UnlockTime;
		foreach (int getRewardScoreIndex in data.GetRewardScoreIndexList)
		{
			RewardedMap[getRewardScoreIndex] = true;
		}
	}

	public void UpdateRewarded(int score)
	{
		RewardedMap[score] = true;
	}

	public string GetBackgroundPath()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CorniceChallenge value = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId).Value;
		return value.BackgroundTexture;
	}

	public string GetTitle()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CorniceChallenge value = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId).Value;
		return value.Title;
	}

	public int GetMarkId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CorniceChallenge value = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId).Value;
		return value.MarkId;
	}

	public int GetMaxScoreConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CorniceChallenge value = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId).Value;
		return value.MaxScore;
	}

	public bool IsRewardAllFinished()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable corniceMeetingChallengeConfig = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId);
		if (corniceMeetingChallengeConfig.HasValue)
		{
			CorniceChallenge value = corniceMeetingChallengeConfig.Value;
			return value.RewardListLength == RewardedMap.Count;
		}
		return false;
	}

	public List<int> GetRewardList()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable corniceMeetingChallengeConfig = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId);
		List<int> list = new List<int>();
		if (corniceMeetingChallengeConfig.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				CorniceChallenge value = corniceMeetingChallengeConfig.Value;
				if (num2 >= value.RewardListLength)
				{
					break;
				}
				value = corniceMeetingChallengeConfig.Value;
				IntPair value2 = value.RewardList(num).Value;
				list.Add(value2.Item1);
				num++;
			}
		}
		return list;
	}

	public IntPair GetRewardPair(int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable corniceMeetingChallengeConfig = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId);
		if (corniceMeetingChallengeConfig.HasValue && index >= 0)
		{
			CorniceChallenge value = corniceMeetingChallengeConfig.Value;
			if (index < value.RewardListLength)
			{
				value = corniceMeetingChallengeConfig.Value;
				return value.RewardList(index).Value;
			}
		}
		return default;
	}

	public bool GetRedDot()
	{
		if (!IsUnlock())
		{
			return false;
		}
		if (GetChallengeNewLocalRedDot())
		{
			return true;
		}
		if (GetScoreRedDot())
		{
			return true;
		}
		return false;
	}

	public bool GetScoreRedDot()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable corniceMeetingChallengeConfig = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(LevelPlayId);
		bool result = false;
		if (corniceMeetingChallengeConfig.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				CorniceChallenge value = corniceMeetingChallengeConfig.Value;
				if (num2 >= value.RewardListLength)
				{
					break;
				}
				int maxScore = MaxScore;
				value = corniceMeetingChallengeConfig.Value;
				IntPair value2 = value.RewardList(num).Value;
				if (maxScore >= value2.Item1 && !RewardedMap.ContainsKey(num))
				{
					result = true;
					break;
				}
				num++;
			}
		}
		return result;
	}

	public void SetChallengeLocalRedDot(bool state)
	{
		ActivityModel.Instance.SaveActivityData(ActivityCorniceMeetingController.Instance.ActivityId, LevelPlayId, 0, 0, state ? 1 : 0);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityCorniceMeetingController.Instance.ActivityId);
	}

	public bool GetChallengeNewLocalRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(ActivityCorniceMeetingController.Instance.ActivityId, 1, LevelPlayId, 0, 0) == 1;
	}
}
