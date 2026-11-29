using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

public class ActivityFunPlayChallengeData(int id) : ActivityExData(id)
{
	private int ChallengeId;

	private long UnlockTime;

	private FunPlayChallengeRewardStatus RewardStatus;

	private Nullable Config;

	private readonly List<FunPlaySharpComment> SharpCommentList = new List<FunPlaySharpComment>();

	private long FinishTime;

	public int Index = -1;

	private const int CLICKQUESTKEY = 200;

	private const int LOCKKEY = 10;

	public void Phrase(FunPlayChallengeInfo data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		ChallengeId = data.ChallengeId;
		Config = ActivityFunPlayConfig.Instance.GetFunPlayActivityChallenge(ChallengeId);
		UnlockTime = data.UnlockTime / 1000;
		RewardStatus = data.RewardStatus;
		SharpCommentList.Clear();
		if (data.SharpCommentIds != null)
		{
			foreach (int sharpCommentId in data.SharpCommentIds)
			{
				Nullable funPlaySharpComment = ActivityFunPlayConfig.Instance.GetFunPlaySharpComment(sharpCommentId);
				if (funPlaySharpComment.HasValue)
				{
					SharpCommentList.Add(funPlaySharpComment.Value);
				}
			}
		}
		SharpCommentList.Sort((FunPlaySharpComment a, FunPlaySharpComment b) => a.VarPriority - b.VarPriority);
		FinishTime = data.FinishTime;
		SaveUnlockState();
		EventSystem.Instance.Emit(EEventName.RefreshActivityFunPlayRedDot, ChallengeId);
		RefreshActivityRedPoint();
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public string GetTitle()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "找不到对应的趣味活动挑战配置", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)ChallengeId)));
			return string.Empty;
		}
		FunPlayActivityChallenge value = Config.Value;
		return value.Title;
	}

	public string GetDesc()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "找不到对应的趣味活动挑战配置", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)ChallengeId)));
			return string.Empty;
		}
		FunPlayActivityChallenge value = Config.Value;
		return value.Desc;
	}

	public string GetTabTitle()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "找不到对应的趣味活动挑战配置", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)ChallengeId)));
			return string.Empty;
		}
		FunPlayActivityChallenge value = Config.Value;
		return value.TabTitle;
	}

	public string GetBackgroundTexturePath()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "找不到对应的趣味活动挑战配置", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)ChallengeId)));
			return string.Empty;
		}
		FunPlayActivityChallenge value = Config.Value;
		return value.BackGroundTexture;
	}

	public bool GetIsUnlock()
	{
		return TimeUtil.Instance.GetServerTime() >= (double)UnlockTime;
	}

	public string GetLeftTimeText()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = Math.Max((double)UnlockTime - serverTime, 1.0);
		return TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText ?? string.Empty;
	}

	public bool CheckRewardStatus(FunPlayChallengeRewardStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return RewardStatus == status;
	}

	public List<FunPlaySharpComment> GetSharpComments()
	{
		return SharpCommentList;
	}

	public int GetChallengeId()
	{
		return ChallengeId;
	}

	public (int Month, int Day) GetFinishMonthAndDay()
	{
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(FinishTime).LocalDateTime;
		return (Month: localDateTime.Month, Day: localDateTime.Day);
	}

	public long GetUnlockTime()
	{
		return UnlockTime;
	}

	public List<TItem>? GetPreviewReward()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "找不到对应的趣味活动挑战配置", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)ChallengeId)));
			return null;
		}
		FunPlayActivityChallenge value = Config.Value;
		if (value.RewardId == 0)
		{
			return null;
		}
		RewardConfig instance = RewardConfig.Instance;
		value = Config.Value;
		return instance.GetDropPackagePreviewItemList(value.RewardId);
	}

	public bool GetRedPoint()
	{
		if (GetUnlockRedDot())
		{
			return true;
		}
		if (CheckRewardStatus((FunPlayChallengeRewardStatus)1))
		{
			return true;
		}
		return false;
	}

	private bool GetUnlockRedDot()
	{
		if (!GetIsUnlock())
		{
			return false;
		}
		return GetLockCache() == 1;
	}

	private void SaveUnlockState()
	{
		bool isUnlock = GetIsUnlock();
		int lockCache = GetLockCache();
		if (!isUnlock)
		{
			if (lockCache == -1)
			{
				ActivityModel.Instance.SaveActivityData(ActivityId, ChallengeId, 10, 0, 1);
			}
		}
		else if (lockCache == 1)
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, 0, 200, 0, 0);
			RefreshActivityRedPoint();
		}
	}

	private int GetLockCache()
	{
		return ActivityModel.Instance.GetActivityCacheData(ActivityId, -1, ChallengeId, 10, 0);
	}

	public void RefreshUnlockRedDot()
	{
		if (GetIsUnlock())
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, ChallengeId, 10, 0, 0);
			EventSystem.Instance.Emit(EEventName.RefreshActivityFunPlayRedDot, ChallengeId);
			RefreshActivityRedPoint();
		}
	}
}
