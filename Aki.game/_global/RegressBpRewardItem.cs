using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class RegressBpRewardItem : GridProxyAbstract<ActivityRegressTaskScoreRewardGridData>
{
	private List<IRegressRewardItemInfo> RewardDataList = new List<IRegressRewardItemInfo>();

	private List<SmallItemGrid> ItemGrids = new List<SmallItemGrid>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SmallItemGrid smallItemGrid = new SmallItemGrid();
		SmallItemGrid smallItemGrid2 = new SmallItemGrid();
		SmallItemGrid smallItemGrid3 = new SmallItemGrid();
		smallItemGrid.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		smallItemGrid2.Initialize(((UActorComponent)GetItem(2)).GetOwner());
		smallItemGrid3.Initialize(((UActorComponent)GetItem(3)).GetOwner());
		ItemGrids = new List<SmallItemGrid> { smallItemGrid, smallItemGrid2, smallItemGrid3 };
		for (int i = 0; i < ItemGrids.Count; i++)
		{
			int idx = i;
			ItemGrids[idx].BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
			ItemGrids[idx].BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				OnExtendToggleClicked(idx);
			});
		}
	}

	private void OnExtendToggleClicked(int index)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		IRegressRewardItemInfo regressRewardItemInfo = ((RewardDataList.Count > index) ? RewardDataList[index] : default(IRegressRewardItemInfo));
		if (regressRewardItemInfo.ItemInfo.HasValue)
		{
			if (regressRewardItemInfo.RewardState == ERegressRewardState.Reached)
			{
				ActivityRegressController.Instance.RequestAllTaskScoreRewards();
				return;
			}
			ItemInfo value = regressRewardItemInfo.ItemInfo.Value;
			int id = value.Id;
			ItemController.Instance.OpenItemTipsByItemId(id);
		}
	}

	public override void Refresh(ActivityRegressTaskScoreRewardGridData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText((gridIndex + 1).ToString(), true);
		}
		RegressBonusReward value = data.Config.Value;
		int drop = value.Drop;
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(drop);
		List<IRegressRewardItemInfo> list = new List<IRegressRewardItemInfo>();
		DropPackage value2;
		DicIntInt value4;
		if (dropPackage.HasValue)
		{
			value2 = dropPackage.Value;
			if (value2.DropPreviewLength > 0)
			{
				DropPackage value3 = dropPackage.Value;
				for (int i = 0; i < value3.DropPreviewLength; i++)
				{
					Nullable val = value3.DropPreview(i);
					if (val.HasValue)
					{
						value4 = val.Value;
						int key = value4.Key;
						value4 = val.Value;
						int value5 = value4.Value;
						Nullable config = ItemConfig.Instance.GetConfig(key);
						if (config.HasValue)
						{
							list.Add(new IRegressRewardItemInfo
							{
								ItemInfo = config.Value,
								ItemCount = value5,
								RewardState = data.RewardState
							});
							break;
						}
					}
				}
			}
		}
		value = data.Config.Value;
		int payDrop = value.PayDrop;
		dropPackage = RewardConfig.Instance.GetDropPackage(payDrop);
		if (dropPackage.HasValue)
		{
			value2 = dropPackage.Value;
			if (value2.DropPreviewLength > 0)
			{
				DropPackage value6 = dropPackage.Value;
				for (int j = 0; j < value6.DropPreviewLength; j++)
				{
					Nullable val2 = value6.DropPreview(j);
					if (val2.HasValue)
					{
						value4 = val2.Value;
						int key2 = value4.Key;
						value4 = val2.Value;
						int value7 = value4.Value;
						Nullable config2 = ItemConfig.Instance.GetConfig(key2);
						if (config2.HasValue)
						{
							list.Add(new IRegressRewardItemInfo
							{
								ItemInfo = config2.Value,
								ItemCount = value7,
								RewardState = data.PayRewardState
							});
						}
					}
				}
			}
		}
		for (int k = 0; k < ItemGrids.Count; k++)
		{
			if (list.Count > k)
			{
				ActivityRegressHelper.RefreshItemGridByData(ItemGrids[k], list[k]);
				ItemGrids[k].SetUiActive(visibility: true);
			}
			else
			{
				ItemGrids[k].SetUiActive(visibility: false);
			}
		}
		RewardDataList = list;
	}
}
