using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardItemLoopList : UiPanelBase
{
	private class EChildType
	{
		public const int ItemLoopList = 0;

		public const int SourceItem = 1;
	}

	private LoopScrollView<RewardSmallItemGrid, RewardItemData>? LoopScrollViewOb;

	private ItemGridBase? SelectedItemGrid;

	private bool? TipsCanSkip;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		LoopScrollViewOb = new LoopScrollView<RewardSmallItemGrid, RewardItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
	}

	protected override void OnBeforeDestroy()
	{
		LoopScrollViewOb = null;
		SelectedItemGrid = null;
	}

	private RewardSmallItemGrid InitItem()
	{
		return NewRewardItem();
	}

	public void Refresh(List<RewardItemData> rewardItemDataList, bool tipsCanSkip = true)
	{
		rewardItemDataList.Sort((RewardItemData aRewardItem, RewardItemData bRewardItem) =>
		{
			EDropItemType dropItemType = aRewardItem.GetDropItemType();
			EDropItemType dropItemType2 = bRewardItem.GetDropItemType();
			if (dropItemType != dropItemType2)
			{
				return dropItemType2 - dropItemType;
			}
			int typeSortIndex = aRewardItem.GetTypeSortIndex();
			int typeSortIndex2 = bRewardItem.GetTypeSortIndex();
			if (typeSortIndex != typeSortIndex2)
			{
				return typeSortIndex2 - typeSortIndex;
			}
			int qualityId = aRewardItem.GetQualityId();
			int qualityId2 = bRewardItem.GetQualityId();
			return (qualityId != qualityId2) ? (qualityId2 - qualityId) : (aRewardItem.ConfigId - bRewardItem.ConfigId);
		});
		LoopScrollViewOb.RefreshByData(rewardItemDataList);
		TipsCanSkip = tipsCanSkip;
	}

	private RewardSmallItemGrid NewRewardItem()
	{
		RewardSmallItemGrid rewardSmallItemGrid = new RewardSmallItemGrid();
		rewardSmallItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		rewardSmallItemGrid.BindOnExtendToggleClicked(OnClickedRewardItem);
		return rewardSmallItemGrid;
	}

	private void OnClickedRewardItem(MediumItemGridExtendCallback callbackParameter)
	{
		SelectedItemGrid?.SetSelected(bSelected: false, bForce: true);
		SelectedItemGrid = callbackParameter.MediumItemGrid;
		RewardItemData obj = callbackParameter.Data as RewardItemData;
		int configId = obj.ConfigId;
		int uniqueId = obj.UniqueId;
		if (uniqueId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemUid(uniqueId, configId, TipsCanSkip ?? true);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(configId, TipsCanSkip ?? true);
		}
	}
}
