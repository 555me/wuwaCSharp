using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsScoreProgressItem : GridProxyAbstract<SurvivorsMilestoneData>
{
	private SurvivorsMilestoneData Data;

	private SmallItemGrid? RewardItemGrid;

	private TItem? RewardItem;

	public Action? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		RewardItemGrid = new SmallItemGrid();
		RewardItemGrid.Initialize(((UActorComponent)GetItem(2)).GetOwner());
		RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		RewardItemGrid.BindOnExtendToggleClicked(OnClickedGrid);
	}

	public override void Refresh(SurvivorsMilestoneData data, bool isSelected, int gridIndex)
	{
		Data = data;
		int num = SurvivorsRogueModel.Instance.ActivityData?.GetMilestoneItemCount() ?? 0;
		GetText(1).SetText(data.Goal.ToString(), true);
		((UUIItem)GetSprite(0)).SetUIActive(data.IsAchieved(num));
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(data.DropId);
		RewardItem = dropPackagePreviewItemList[0];
		RefreshGrid(num);
	}

	private void RefreshGrid(int currentCount)
	{
		bool lockBlackVisible = !Data.IsAchieved(currentCount);
		bool value = Data.IsReceivable(currentCount);
		bool isGot = Data.IsGot;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = Data,
			ItemConfigId = RewardItem.Value.ItemData.ItemId,
			BottomText = RewardItem.Value.Count.ToString(),
			IsReceivableVisible = value,
			IsReceivedVisible = isGot,
			IsRedDotVisible = value
		};
		RewardItemGrid.Apply(parameters);
		RewardItemGrid.SetLockBlackVisible(lockBlackVisible);
	}

	private void OnClickedGrid(MediumItemGridExtendCallback _)
	{
		int currentPoint = SurvivorsRogueModel.Instance.ActivityData?.GetMilestoneItemCount() ?? 0;
		if (Data.IsReceivable(currentPoint))
		{
			OnClickToGet?.Invoke();
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
		}
	}

	public override object GetKey(SurvivorsMilestoneData data, int displayIndex)
	{
		return data.DropId;
	}
}
