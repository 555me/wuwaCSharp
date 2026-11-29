using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class GiftItem : GridProxyAbstract<int>
{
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = data;
		Nullable scoreRewardConfigById = SpringManorConfig.Instance.GetScoreRewardConfigById(data);
		UUIText? text = GetText(1);
		SpringFestivalScoreReward value = scoreRewardConfigById.Value;
		text.SetText(value.Score.ToString(), true);
		int currentMilestone = SpringManorModel.Instance.ActivityData.GetCurrentMilestone();
		value = scoreRewardConfigById.Value;
		bool uIActive = currentMilestone >= value.Score;
		((UUIItem)GetSprite(0)).SetUIActive(uIActive);
		RewardConfig instance = RewardConfig.Instance;
		value = scoreRewardConfigById.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
		ItemGrid = dropPackagePreviewItemList[0];
		RefreshGrid(scoreRewardConfigById.Value);
	}

	private void RefreshGrid(SpringFestivalScoreReward config)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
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

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreRewardConfigById = SpringManorConfig.Instance.GetScoreRewardConfigById(ConfigId);
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		SpringFestivalScoreReward value = scoreRewardConfigById.Value;
		if (activityData.IsScoreRewardCanReceived(value.Id))
		{
			SpringManorController.Instance?.RequestScoreRewardReceive(ReceiveCallback);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemGrid.Value.ItemData.ItemId);
		}
	}
}
