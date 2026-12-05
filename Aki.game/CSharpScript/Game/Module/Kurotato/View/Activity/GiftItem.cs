using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

internal class GiftItem : GridProxyAbstract<int>
{
	private enum EGift
	{
		SpriteBackground,
		TextNum,
		ItemGrid
	}

	private int ConfigId;

	private SmallItemGrid? ItemGridGrid;

	private TItem? ItemGrid;

	public Action? ReceiveCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemGridGrid = new SmallItemGrid();
		ItemGridGrid.Initialize(((UActorComponent)GetItem(2)).GetOwner());
		ItemGridGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGridGrid.BindOnExtendToggleClicked(OnClickedGrid);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = data;
		KurotatoScoreAward value = KurotatoConfig.Instance.GetKurotatoScoreAwardConfigById(data).Value;
		GetText(1).SetText(value.Score.ToString(), true);
		bool uIActive = KurotatoActivityController.Instance.GetActivityData().GetCurrentMilestone() >= value.Score;
		((UUIItem)GetSprite(0)).SetUIActive(uIActive);
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(value.DropId);
		ItemGrid = dropPackagePreviewItemList[0];
		RefreshGrid(value);
	}

	private void RefreshGrid(KurotatoScoreAward config)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		KurotatoActivityData? activityData = KurotatoActivityController.Instance.GetActivityData();
		bool flag = activityData.IsScoreRewardCanReceived(config.Id);
		bool flag2 = activityData.IsScoreRewardReceived(config.Id);
		bool lockBlackVisible = !flag && !flag2;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = config,
			ItemConfigId = ItemGrid.Value.ItemData.ItemId,
			BottomText = ItemGrid.Value.Count.ToString(),
			IsReceivableVisible = flag,
			IsReceivedVisible = flag2,
			IsRedDotVisible = flag
		};
		ItemGridGrid.Apply(parameters);
		ItemGridGrid.SetLockBlackVisible(lockBlackVisible);
	}

	private void OnClickedGrid(MediumItemGridExtendCallback cb)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		KurotatoScoreAward value = KurotatoConfig.Instance.GetKurotatoScoreAwardConfigById(ConfigId).Value;
		if (KurotatoActivityController.Instance.GetActivityData().IsScoreRewardCanReceived(value.Id))
		{
			KurotatoActivityController.Instance.RequestScoreRewardReceive(ReceiveCallback);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemGrid.Value.ItemData.ItemId);
		}
	}
}
