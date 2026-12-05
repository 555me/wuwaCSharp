using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class AbyssChallengeData
{
	private int ChallengeId;

	private bool IfUnlock;

	private bool CanChallenge;

	private long UnlockTime;

	private bool ConditionFinishState;

	private int MaxProgress;

	private bool IfPass;

	public int GetChallengeId()
	{
		return ChallengeId;
	}

	public bool GetIfUnlock()
	{
		return IfUnlock;
	}

	public bool GetCanChallenge()
	{
		return CanChallenge;
	}

	public bool GetConditionFinishState()
	{
		return ConditionFinishState;
	}

	public long GetUnlockTime()
	{
		return UnlockTime;
	}

	public Nullable GetConfig()
	{
		return ConfigAbyssInstById.GetConfig(ChallengeId, true);
	}

	public bool GetOverUnlockTime()
	{
		return TimeUtil.Instance.GetServerTime() >= (double)UnlockTime;
	}

	public string GetLeftTimeText()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = Math.Max((double)UnlockTime - serverTime, 1.0);
		return TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText ?? "";
	}

	public TItem[] GetReward()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		AbyssInst value = GetConfig().Value;
		int dropPreviewId = value.DropPreviewId;
		if (dropPreviewId > 0)
		{
			DropPackage value2 = RewardConfig.Instance.GetDropPackage(dropPreviewId).Value;
			foreach (KeyValuePair<int, int> item2 in value2.DropPreview())
			{
				int key = item2.Key;
				int value3 = item2.Value;
				TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value3);
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public int GetMaxProgress()
	{
		return MaxProgress;
	}

	public bool GetIfPass()
	{
		return IfPass;
	}

	public void Phrase(AbyssChallenge data)
	{
		ChallengeId = data.ChallengeId;
		IfUnlock = data.Unlock;
		CanChallenge = data.CanChallenge;
		UnlockTime = data.UnlockTime / 1000;
		ConditionFinishState = data.IsConditionUnlock;
		MaxProgress = data.MaxProgress;
		IfPass = data.Passed;
	}
}
