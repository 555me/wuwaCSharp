using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PopupComponentRewardList : UiPanelBase
{
	protected GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(0), OnCreateRewardItem);
	}

	public void Refresh(MapGridData gridData)
	{
		if (gridData.RewardItemIdList.Count == 0 || gridData.IsExplore)
		{
			SetActive(visibility: false);
			return;
		}
		List<TItem> list = new List<TItem>();
		foreach (int rewardItemId in gridData.RewardItemIdList)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(rewardItemId, 0), 0);
			list.Add(item);
		}
		ItemLayout.RefreshByData(list);
	}

	private CommonItemSmallItemGrid OnCreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}
}
