using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardItemList : UiPanelBase
{
	private class EChildType
	{
		public const int ItemContentItem = 0;

		public const int SourceItem = 1;

		public const int ScrollViewWithScrollbar = 2;
	}

	private UUIItem? SourceItem;

	private GenericScrollViewNew<RewardSmallItemGrid, RewardItemData>? GenericScrollView;

	private ItemGridBase? SelectedItemGrid;

	private bool? TipsCanSkip;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		SourceItem = GetItem(1);
		SourceItem.SetUIActive(false);
		GenericScrollView = new GenericScrollViewNew<RewardSmallItemGrid, RewardItemData>(GetScrollViewWithScrollbar(2), OnCreateRewardItem);
	}

	protected override void OnBeforeDestroy()
	{
		SelectedItemGrid = null;
		GenericScrollView = null;
	}

	private RewardSmallItemGrid OnCreateRewardItem()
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
		GenericScrollView.RefreshByData(rewardItemDataList);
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
			ItemController.Instance.OpenItemTipsByItemUid(uniqueId, configId);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(configId, TipsCanSkip ?? true);
		}
	}
}
