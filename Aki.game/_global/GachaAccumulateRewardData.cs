using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;

public class GachaAccumulateRewardData
{
	public int Id;

	public int GroupId;

	public int GachaNum;

	public readonly Dictionary<int, int> RewardContent = new Dictionary<int, int>();

	public EGachaAccumulateRewardStatus Status;

	public bool IsBigReward;

	public int CycleCount;

	public int CycleRewardedTimes;

	public bool IsPreView;

	public bool NeedAutoOpenTips;

	public RewardItemData[] GetRewardItemList()
	{
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (KeyValuePair<int, int> item in RewardContent)
		{
			list.Add(new RewardItemData(item.Key, item.Value));
		}
		return list.ToArray();
	}

	public bool GetIfResonantGift()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, int> item in RewardContent)
		{
			Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(item.Key);
			if (!itemConfig.HasValue)
			{
				continue;
			}
			ItemInfo val = itemConfig.GetValueOrDefault();
			if (val.ItemType != 11)
			{
				continue;
			}
			val = itemConfig.Value;
			int num = (val.Parameters().TryGetValue(2, out var value) ? value : 0);
			if (num == 0)
			{
				continue;
			}
			Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(num);
			if (giftPackageConfig.HasValue)
			{
				GiftPackage valueOrDefault = giftPackageConfig.GetValueOrDefault();
				if ((int)valueOrDefault.Type == 6)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GetIfCyclic()
	{
		return CycleCount != 0;
	}

	public int GetCyclicPendingClaimCount(int currentGachaNum, int baseGachaNum)
	{
		if (!GetIfCyclic())
		{
			return 0;
		}
		if (GachaNum <= 0)
		{
			return 0;
		}
		int num = baseGachaNum + GachaNum;
		if (currentGachaNum < num)
		{
			return 0;
		}
		int val = (int)Math.Floor((double)(currentGachaNum - baseGachaNum) / (double)GachaNum);
		int val2 = ((CycleCount == -1) ? int.MaxValue : CycleCount);
		int num2 = Math.Min(val, val2) - CycleRewardedTimes;
		if (num2 <= 0)
		{
			return 0;
		}
		return num2;
	}
}
