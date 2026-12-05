using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreHonamiTowerSuccessItem : UiPanelBase
{
	private class ESuccessItemType
	{
		public const int RecordLayout = 0;

		public const int RewardTitleText = 1;

		public const int RewardItem = 2;

		public const int RewardLayout = 3;
	}

	private ItemGridBase SelectedItemGrid;

	private GenericLayout<HonamiTowerRecordItem, IHonamiTowerRecordData> RecordLayout;

	private GenericLayout<RewardSmallItemGrid, RewardItemData> RewardLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RecordLayout = new GenericLayout<HonamiTowerRecordItem, IHonamiTowerRecordData>((UUILayoutBase)(object)GetVerticalLayout(0), OnCreateRecordItem);
		RewardLayout = new GenericLayout<RewardSmallItemGrid, RewardItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), OnCreateRewardItem);
	}

	public void Refresh(IHonamiTowerSuccessData data)
	{
		RecordLayout?.RefreshByData(data.RecordItemList);
		RefreshRewardList(new List<RewardItemData>(data.RewardItemList));
	}

	private HonamiTowerRecordItem OnCreateRecordItem()
	{
		return new HonamiTowerRecordItem();
	}

	private void RefreshRewardList(List<RewardItemData> rewardList)
	{
		bool flag = rewardList.Count > 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		rewardList.Sort((RewardItemData aRewardItem, RewardItemData bRewardItem) =>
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
		RewardLayout?.RefreshByData(rewardList);
	}

	private RewardSmallItemGrid OnCreateRewardItem()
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
