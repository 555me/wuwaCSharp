using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class ArtemisActivityData : ActivityBaseData
{
	private int CacheActivityId;

	private int UnlockIndex;

	private int RewardedIndex;

	public int GetCacheActivityId => CacheActivityId;

	public int GetUnlockIndex => UnlockIndex;

	public int GetRewardedIndex => RewardedIndex;

	protected override void PhraseEx(ActivityData data)
	{
		if (data != null)
		{
			ArtemisActivityInfo artemisActivityInfo = data.ArtemisActivityInfo;
			if (artemisActivityInfo != null)
			{
				SetCacheActivityId(artemisActivityInfo.ActivityId);
				SetUnlockIndex(artemisActivityInfo.UnlockIndex);
				SetRewardedIndex(artemisActivityInfo.RewardedIndex);
			}
		}
	}

	public void SetCacheActivityId(int id)
	{
		CacheActivityId = id;
	}

	public void SetUnlockIndex(int index)
	{
		UnlockIndex = index;
	}

	public void SetRewardedIndex(int index)
	{
		RewardedIndex = index;
	}

	public EArtemisState? GetArtemisStatus(int day)
	{
		int num = day + 1;
		if (num <= UnlockIndex)
		{
			if (num <= RewardedIndex)
			{
				return EArtemisState.Rewarded;
			}
			if (num == RewardedIndex + 1)
			{
				return EArtemisState.Unlock;
			}
		}
		return EArtemisState.Lock;
	}

	public int GetArtemisRewardedIndex()
	{
		return Math.Max(RewardedIndex - 1, 0);
	}

	public int GetArtemisUnlockIndex()
	{
		return Math.Max(UnlockIndex - 1, 0);
	}

	public int GetArtemisDefaultOpenIndex()
	{
		int num = ((UnlockIndex <= RewardedIndex) ? UnlockIndex : (RewardedIndex + 1));
		return Math.Max(num - 1, 0);
	}

	public bool GetCanReceive()
	{
		return UnlockIndex > RewardedIndex;
	}

	public override bool GetExDataRedPointShowState()
	{
		return GetCanReceive();
	}

	protected override bool GetExDataFinishShowState()
	{
		if (UnlockIndex == RewardedIndex)
		{
			IReadOnlyList<Artemis> artemisGroupByActivityId = ArtemisActivityConfig.Instance.GetArtemisGroupByActivityId(CacheActivityId);
			return UnlockIndex == (artemisGroupByActivityId?.Count ?? 0);
		}
		return false;
	}
}
