using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseSpecialRewardData
{
	private TrapDefenseSpecialReward Config;

	public int Id;

	public string Desc = "";

	public List<TItem> ItemList = new List<TItem>();

	public int CurrentProgress;

	public int TotalProgress;

	public ETrapDefenseRewardState State = ETrapDefenseRewardState.InProgress;

	public static TrapDefenseSpecialRewardData Create(TrapDefenseSpecialReward config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseSpecialRewardData trapDefenseSpecialRewardData = new TrapDefenseSpecialRewardData();
		trapDefenseSpecialRewardData.Config = config;
		trapDefenseSpecialRewardData.Init();
		return trapDefenseSpecialRewardData;
	}

	public void UpdateByServerData(TrapDefenseRewardInfo serverData)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		State = TrapDefenseDefine.trapDefenseRewardServerState2ClientState[serverData.TaskInfo.Status];
		CurrentProgress = serverData.TaskInfo.Current;
		TotalProgress = serverData.TaskInfo.Target;
	}

	private void Init()
	{
		Id = Config.Id;
		Desc = Config.Desc;
		InitRewardItemList();
	}

	private void InitRewardItemList()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ItemList.Clear();
		Nullable config = ConfigDropPackageById.GetConfig(Config.RewardId, true);
		if (!config.HasValue)
		{
			return;
		}
		DropPackage value = config.Value;
		foreach (DicIntInt item in value.DropPreviewIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value2 = current.Value;
			ItemList.Add(new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value2
			});
		}
	}
}
