using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class ActivityPhantomCollectData : ActivityBaseData
{
	public PhantomCollectReward[]? PhantomCollectRewardList;

	protected override void PhraseEx(ActivityData data)
	{
		if (data.PhantomCollectActivity != null)
		{
			PhantomCollectRewardList = NoLinq.ToArray<PhantomCollectReward>((IEnumerable<PhantomCollectReward>)data.PhantomCollectActivity.PhantomCollectRewards);
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		PhantomCollectReward[] phantomCollectRewardList = PhantomCollectRewardList;
		for (int i = 0; i < phantomCollectRewardList.Length; i++)
		{
			if ((int)phantomCollectRewardList[i].State != 2)
			{
				return false;
			}
		}
		return true;
	}

	public PhantomCollectReward[]? GetPhantomCollectRewardList()
	{
		return PhantomCollectRewardList ?? new PhantomCollectReward[0];
	}

	public PhantomCollectReward? GetPhantomCollectRewardById(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (PhantomCollectRewardList == null)
		{
			return null;
		}
		PhantomCollectReward[] phantomCollectRewardList = PhantomCollectRewardList;
		foreach (PhantomCollectReward val in phantomCollectRewardList)
		{
			if ((int)val.Type == id)
			{
				return val;
			}
		}
		return null;
	}

	public int[] GetCollectPhantomList()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityPhantomCollectConfig.Instance?.GetPhantomCollectConfig(ActivityPhantomCollectController.Instance.ActivityId);
		if (!val.HasValue)
		{
			return new int[0];
		}
		PhantomCollectActivity value = val.Value;
		return value.Phantoms();
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		bool result = false;
		if (PhantomCollectRewardList != null)
		{
			PhantomCollectReward[] phantomCollectRewardList = PhantomCollectRewardList;
			for (int i = 0; i < phantomCollectRewardList.Length; i++)
			{
				if ((int)phantomCollectRewardList[i].State == 1)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public int GetCollectPhantomCount()
	{
		int[] collectPhantomList = GetCollectPhantomList();
		int num = 0;
		int[] array = collectPhantomList;
		foreach (int monsterId in array)
		{
			if (PhantomBattleModel.Instance.GetPhantomIsUnlock(monsterId))
			{
				num++;
			}
		}
		return num;
	}

	public void UpadatePhantomCollectReward(PhantomCollectReward reward)
	{
		if (PhantomCollectRewardList != null)
		{
			int num = Array.FindIndex(PhantomCollectRewardList, (PhantomCollectReward item) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return item.Type == reward.Type;
			});
			if (num != -1)
			{
				PhantomCollectRewardList[num] = reward;
			}
		}
	}
}
