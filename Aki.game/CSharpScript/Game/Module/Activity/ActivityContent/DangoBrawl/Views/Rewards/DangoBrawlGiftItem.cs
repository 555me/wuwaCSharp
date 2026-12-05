using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Rewards;

internal class DangoBrawlGiftItem : GridProxyAbstract<int>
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

	private DangoBrawlOutGameData OutGameData => ActivityDangoBrawlController.Instance.MyActivityData.GetOutGameData();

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
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = data;
		DangoBrawlScoreReward value = DangoBrawlConfig.Instance.GetScoreRewardConfigById(data).Value;
		UUISprite sprite = GetSprite(0);
		UUIText text = GetText(1);
		bool flag = OutGameData.GetCurrentMilestone() >= value.Score;
		bool flag2 = flag;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag2, ref val);
		text.SetText(value.Score.ToString(), true);
		bool flag3 = flag;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag3, ref val);
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(value.DropId);
		ItemGrid = dropPackagePreviewItemList[0];
		RefreshGrid(value);
	}

	private void RefreshGrid(DangoBrawlScoreReward config)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		bool flag = OutGameData.IsScoreRewardCanReceived(config.Id);
		bool flag2 = OutGameData.IsScoreRewardReceived(config.Id);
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
		DangoBrawlScoreReward value = DangoBrawlConfig.Instance.GetScoreRewardConfigById(ConfigId).Value;
		if (OutGameData.IsScoreRewardCanReceived(value.Id))
		{
			ActivityDangoBrawlController.Instance.RequestDangoBrawlScoreReward(ReceiveCallback);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemGrid.Value.ItemData.ItemId);
		}
	}
}
