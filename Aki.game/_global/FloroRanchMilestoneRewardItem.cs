using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchMilestoneRewardItem : GridProxyAbstract<FloroRanchMilestoneData>
{
	private class EItemComponent
	{
		public const int SpriteBg = 0;

		public const int TxtGoal = 1;

		public const int RewardItem = 2;
	}

	private FloroRanchMilestoneData Data;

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

	public override void Refresh(FloroRanchMilestoneData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GetText(1).SetText(data.Goal.ToString(), true);
		((UUIItem)GetSprite(0)).SetUIActive(data.IsFinished);
		if (data.RewardList != null && data.RewardList.Count > 0)
		{
			RewardItem = data.RewardList[0];
		}
		RefreshGrid();
	}

	private void RefreshGrid()
	{
		bool lockBlackVisible = !Data.IsFinished;
		bool value = Data.IsFinished && !Data.IsReceive;
		bool isReceive = Data.IsReceive;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = Data,
			ItemConfigId = RewardItem.Value.ItemData.ItemId,
			BottomText = RewardItem.Value.Count.ToString(),
			IsReceivableVisible = value,
			IsReceivedVisible = isReceive,
			IsRedDotVisible = value
		};
		RewardItemGrid.Apply(parameters);
		RewardItemGrid.SetLockBlackVisible(lockBlackVisible);
	}

	private void OnClickedGrid(MediumItemGridExtendCallback onExtendToggleClickedCallback)
	{
		if (Data.IsFinished && !Data.IsReceive)
		{
			OnClickToGet?.Invoke();
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
		}
	}
}
