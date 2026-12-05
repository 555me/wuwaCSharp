using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRewardProgressItem : GridProxyAbstract<FishingRewardProgressData>
{
	private class EItemComponent
	{
		public const int SpriteBg = 0;

		public const int TxtGoal = 1;

		public const int RewardItem = 2;
	}

	private FishingRewardProgressData Data;

	private SmallItemGrid? RewardItemGrid;

	private TItem? RewardItem;

	public Action? OnClickToGet;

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
		RewardItemGrid = new SmallItemGrid();
		RewardItemGrid.Initialize(((UActorComponent)GetItem(2)).GetOwner());
		RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		RewardItemGrid.BindOnExtendToggleClicked(OnClickedGrid);
	}

	public override void Refresh(FishingRewardProgressData data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable fishingActivityMilestone = FishingConfig.Instance.GetFishingActivityMilestone(data.Id);
		UUIText? text = GetText(1);
		FishingActivityMilestone value = fishingActivityMilestone.Value;
		text.SetText(value.ItemNum.ToString(), true);
		UUISprite? sprite = GetSprite(0);
		bool flag = data.IsFulfilled();
		Nullable val = ((UUIItem)GetSprite(0)).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		RewardConfig instance = RewardConfig.Instance;
		value = fishingActivityMilestone.Value;
		RewardItem = instance.GetDropPackagePreviewItemList(value.DropId)[0];
		RefreshGrid();
	}

	private void RefreshGrid()
	{
		bool lockBlackVisible = !Data.IsFulfilled();
		bool value = Data.IsDone();
		bool value2 = Data.IsReceivable();
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = Data,
			ItemConfigId = RewardItem.Value.ItemData.ItemId,
			BottomText = RewardItem.Value.Count.ToString(),
			IsReceivableVisible = value2,
			IsReceivedVisible = value,
			IsRedDotVisible = value2
		};
		RewardItemGrid.Apply(parameters);
		RewardItemGrid.SetLockBlackVisible(lockBlackVisible);
	}

	private void OnClickedGrid(MediumItemGridExtendCallback callback)
	{
		if (Data.IsReceivable())
		{
			OnClickToGet?.Invoke();
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
		}
	}
}
