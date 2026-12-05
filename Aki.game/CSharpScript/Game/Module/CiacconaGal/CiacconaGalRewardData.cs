using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalRewardData
{
	private bool IsReceivedInternal;

	private bool CanReceiveInternal;

	private readonly CiacconaActivityReward Config;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaActivityReward config = Config;
			return config.Id;
		}
	}

	public int ActivityId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaActivityReward config = Config;
			return config.ActivityId;
		}
	}

	public int RewardId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaActivityReward config = Config;
			return config.RewardId;
		}
	}

	public TItem[] RewardItemDataList
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			List<TItem> list = new List<TItem>();
			Nullable config = ConfigDropPackageById.GetConfig(RewardId, true);
			if (!config.HasValue)
			{
				return list.ToArray();
			}
			DropPackage value = config.Value;
			foreach (var (itemId, count) in value.DropPreview())
			{
				list.Add(new TItem
				{
					ItemData = new InventoryDefine.GetItemData(itemId, 0),
					Count = count
				});
			}
			return list.ToArray();
		}
	}

	public string Title
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaActivityReward config = Config;
			return config.Title;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CiacconaActivityReward config = Config;
			return config.Desc;
		}
	}

	public bool CanReceive => CanReceiveInternal;

	public bool IsReceived => IsReceivedInternal;

	public CiacconaGalRewardData(CiacconaActivityReward config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateByServerData(CiacconaScheduleRewardPbData data)
	{
		CanReceiveInternal = data.CanReward;
		IsReceivedInternal = data.TakeReward;
	}
}
