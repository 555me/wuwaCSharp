using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestRewardItemList : UiPanelBase
{
	private static class EChildType
	{
		public const int ItemContentItem = 0;

		public const int SourceItem = 1;

		public const int ScrollViewWithScrollbar = 2;
	}

	private UUIItem? SourceItem;

	private GenericScrollViewNew<QuestRewardItemGrid, RewardItemData>? GenericScrollView;

	private ItemGridBase? SelectedItemGrid;

	public QuestRewardItemList(AActor? rootActor)
	{
		if (rootActor != null)
		{
			CreateThenShowByActor(rootActor);
		}
	}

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
		GenericScrollView = new GenericScrollViewNew<QuestRewardItemGrid, RewardItemData>(GetScrollViewWithScrollbar(2), OnCreateRewardItem);
	}

	private QuestRewardItemGrid OnCreateRewardItem()
	{
		QuestRewardItemGrid questRewardItemGrid = new QuestRewardItemGrid();
		questRewardItemGrid.ItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		questRewardItemGrid.ItemGrid.BindOnExtendToggleClicked(OnClickedRewardItem);
		return questRewardItemGrid;
	}

	public void Refresh(List<RewardItemData> rewardItemDataList)
	{
		rewardItemDataList.Sort((RewardItemData aRewardItem, RewardItemData bRewardItem) =>
		{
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
	}

	private void OnClickedRewardItem(MediumItemGridExtendCallback callbackParameter)
	{
		SelectedItemGrid?.SetSelected(bSelected: false, bForce: true);
		SelectedItemGrid = callbackParameter.MediumItemGrid;
		RewardItemData rewardItemData = (RewardItemData)callbackParameter.Data;
		int configId = rewardItemData.ConfigId;
		int uniqueId = rewardItemData.UniqueId;
		if (uniqueId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemUid(uniqueId, configId);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(configId);
		}
	}
}
