using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BattlePassRewardGridItem : GridProxyAbstract<BattlePassRewardData>
{
	private enum EComponents
	{
		LevelText,
		Item1,
		Item2,
		Item3
	}

	private readonly List<BattlePassSmallGridItem> CommonItemGridViews = new List<BattlePassSmallGridItem>();

	private BattlePassRewardData? RewardData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	private void ClickCallFree(MediumItemGridExtendCallback callbackParameter)
	{
		int itemId = ((TItem)callbackParameter.Data).ItemData.ItemId;
		OnClickItem(RewardData.FreeRewardItem[0].ItemType.Value, itemId, (BattlePassType)0);
	}

	private void OnClickItem(EBattlePassItemType itemType, int itemId, BattlePassType payType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (itemType == EBattlePassItemType.CanGet)
		{
			BattlePassController.Instance.RequestTakeBattlePassReward(payType, RewardData.Level.Value, itemId, GridIndex);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(itemId);
		}
	}

	private void ClickCallPayItem1(MediumItemGridExtendCallback callbackParameter)
	{
		int itemId = ((TItem)callbackParameter.Data).ItemData.ItemId;
		OnClickItem(RewardData.PayRewardItem[0].ItemType.Value, itemId, (BattlePassType)1);
	}

	private void ClickCallPayItem2(MediumItemGridExtendCallback callbackParameter)
	{
		int itemId = ((TItem)callbackParameter.Data).ItemData.ItemId;
		OnClickItem(RewardData.PayRewardItem[1].ItemType.Value, itemId, (BattlePassType)1);
	}

	protected override void OnStart()
	{
		BattlePassSmallGridItem battlePassSmallGridItem = new BattlePassSmallGridItem();
		battlePassSmallGridItem.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		battlePassSmallGridItem.BindOnExtendToggleClicked(ClickCallFree);
		CommonItemGridViews.Add(battlePassSmallGridItem);
		BattlePassSmallGridItem battlePassSmallGridItem2 = new BattlePassSmallGridItem();
		battlePassSmallGridItem2.Initialize(((UActorComponent)GetItem(2)).GetOwner());
		battlePassSmallGridItem2.BindOnExtendToggleClicked(ClickCallPayItem1);
		CommonItemGridViews.Add(battlePassSmallGridItem2);
		BattlePassSmallGridItem battlePassSmallGridItem3 = new BattlePassSmallGridItem();
		battlePassSmallGridItem3.Initialize(((UActorComponent)GetItem(3)).GetOwner());
		battlePassSmallGridItem3.BindOnExtendToggleClicked(ClickCallPayItem2);
		CommonItemGridViews.Add(battlePassSmallGridItem3);
	}

	public override void Refresh(BattlePassRewardData data, bool isLoop, int gridIndex)
	{
		RewardData = data;
		GetText(0).SetText(data.Level.Value.ToString(), true);
		if (data.FreeRewardItem.Count == 1)
		{
			int index = 0;
			BattlePassSmallGridItem battlePassSmallGridItem = CommonItemGridViews[index];
			battlePassSmallGridItem.SetActive(visibility: true);
			battlePassSmallGridItem.RefreshItem(data.FreeRewardItem[index].Item.Value, data.FreeRewardItem[index].ItemType.Value);
		}
		else
		{
			CommonItemGridViews[0].SetActive(visibility: false);
		}
		if (data.PayRewardItem.Count == 2)
		{
			BattlePassSmallGridItem battlePassSmallGridItem2 = CommonItemGridViews[1];
			BattlePassSmallGridItem battlePassSmallGridItem3 = CommonItemGridViews[2];
			battlePassSmallGridItem2.SetActive(visibility: true);
			battlePassSmallGridItem3.SetActive(visibility: true);
			battlePassSmallGridItem2.RefreshItem(data.PayRewardItem[0].Item.Value, data.PayRewardItem[0].ItemType.Value);
			battlePassSmallGridItem3.RefreshItem(data.PayRewardItem[1].Item.Value, data.PayRewardItem[1].ItemType.Value);
		}
		else if (data.PayRewardItem.Count == 1)
		{
			CommonItemGridViews[1].SetActive(visibility: true);
			CommonItemGridViews[2].SetActive(visibility: false);
			CommonItemGridViews[1].RefreshItem(data.PayRewardItem[0].Item.Value, data.PayRewardItem[0].ItemType.Value);
		}
		else
		{
			CommonItemGridViews[1].SetActive(visibility: false);
			CommonItemGridViews[2].SetActive(visibility: false);
		}
	}

	public int GetGirdLevel()
	{
		return RewardData?.Level ?? (-1);
	}
}
