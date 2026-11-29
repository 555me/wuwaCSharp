using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreDangoAbyssSuccessItem : UiPanelBase
{
	private class EComponent
	{
		public const int ProgressItem = 0;

		public const int ProgressText = 1;

		public const int RewardGridLayout = 2;

		public const int RewardItem = 3;

		public const int MaxText = 4;

		public const int LayoutRoot = 5;
	}

	private ItemGridBase? SelectedItemGrid;

	private GenericLayout<RewardSmallItemGrid, RewardItemData>? GenericScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GenericScrollView = new GenericLayout<RewardSmallItemGrid, RewardItemData>((UUILayoutBase)(object)GetGridLayout(2), OnCreateRewardItem);
	}

	public void Refresh(IDangoAbyssSuccessData data)
	{
		RefreshReward(data.RewardItemData);
		RefreshProgress(data.Progress);
	}

	private void RefreshProgress(float progress)
	{
		int num = (int)Math.Floor(progress * 100f);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "AbyssLevelProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
	}

	private void RefreshReward(List<RewardItemData> rewardItemDataList)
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
		GetItem(5).SetUIActive(rewardItemDataList.Count > 0);
	}

	private RewardSmallItemGrid OnCreateRewardItem()
	{
		return NewRewardItem();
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
			ItemController.Instance.OpenItemTipsByItemId(configId);
		}
	}
}
