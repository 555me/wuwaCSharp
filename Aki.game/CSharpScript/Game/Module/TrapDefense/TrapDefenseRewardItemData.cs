using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRewardItemData
{
	private Nullable Config;

	public int Id;

	public ETrapDefenseRewardType Type;

	public string Desc = "";

	public List<TItem> ItemList = new List<TItem>();

	public ETrapDefenseRewardState State;

	public double StartTime;

	public int CurProgress;

	public int Target;

	public static TrapDefenseRewardItemData Create(TrapDefenseReward config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseRewardItemData trapDefenseRewardItemData = new TrapDefenseRewardItemData();
		trapDefenseRewardItemData.Config = config;
		trapDefenseRewardItemData.Id = config.Id;
		trapDefenseRewardItemData.Init();
		return trapDefenseRewardItemData;
	}

	public void UpdateByServerData(TrapDefenseRewardInfo serverData)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ConditionTask taskInfo = serverData.TaskInfo;
		if (((taskInfo != null) ? new int?(taskInfo.Id) : ((int?)null)) == Id)
		{
			State = TrapDefenseDefine.trapDefenseRewardServerState2ClientState[taskInfo.Status];
			double startTime = (double)serverData.LimitBeginTime * TimeUtil.Instance.Millisecond;
			double endTime = (double)serverData.LimitEndTime * TimeUtil.Instance.Millisecond;
			if (!TimeUtil.Instance.IsInTimeSpan(startTime, endTime))
			{
				State = ETrapDefenseRewardState.Lock;
			}
			StartTime = startTime;
			CurProgress = ((taskInfo != null) ? taskInfo.Current : 0);
			Target = ((taskInfo != null) ? taskInfo.Target : 0);
		}
	}

	public string GetUnlockRemainTimeStr()
	{
		if (State != ETrapDefenseRewardState.Lock)
		{
			return "";
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = StartTime - serverTime;
		if (num <= 0.0)
		{
			return "";
		}
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(num);
		return ((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? "";
	}

	private void Init()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			TrapDefenseReward value = Config.Value;
			Type = (ETrapDefenseRewardType)value.Type;
			value = Config.Value;
			Desc = value.Desc;
			InitRewardItemList();
		}
	}

	private void InitRewardItemList()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ItemList.Clear();
		TrapDefenseReward value = Config.Value;
		Nullable config = ConfigDropPackageById.GetConfig(value.RewardId, true);
		if (!config.HasValue)
		{
			return;
		}
		DropPackage value2 = config.Value;
		foreach (DicIntInt item in value2.DropPreviewIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value3 = current.Value;
			ItemList.Add(new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value3
			});
		}
	}
}
