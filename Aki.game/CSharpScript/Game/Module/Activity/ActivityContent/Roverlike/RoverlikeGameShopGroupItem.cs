using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopGroupItem : GridProxyAbstract<IRoverlikeGameShopGroupData>
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int ItemLayout = 1;

		public const int ItemShopGrid = 2;
	}

	private GenericLayout<RoverlikeGameShopGrid, IRoverlikeGameShopGridData>? ItemLayout;

	private Action<IRoverlikeGameShopGridData>? OnGridSelect;

	private Action<ERoverlikeGameShopItemType>? OnGridsRefreshed;

	public void BindOnGridSelect(Action<IRoverlikeGameShopGridData> cb)
	{
		OnGridSelect = cb;
	}

	public void BindOnGridsRefreshed(Action<ERoverlikeGameShopItemType> cb)
	{
		OnGridsRefreshed = cb;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<RoverlikeGameShopGrid, IRoverlikeGameShopGridData>((UUILayoutBase)(object)GetGridLayout(1), CreateShopGrid);
	}

	public override void Refresh(IRoverlikeGameShopGroupData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleTextKey);
		ERoverlikeGameShopItemType groupType = data.GroupType;
		ItemLayout.RefreshByData(data.Grids, () =>
		{
			OnGridsRefreshed?.Invoke(groupType);
		});
	}

	public override object GetKey(IRoverlikeGameShopGroupData data, int displayIndex)
	{
		return data.GroupType;
	}

	public void SetGridSelected(int incId, bool selected)
	{
		if (ItemLayout != null)
		{
			ItemLayout.GetLayoutItemByKey(incId)?.SetSelected(selected);
		}
	}

	public UUIItem? GetGridNavigationItem(int incId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		GenericLayout<RoverlikeGameShopGrid, IRoverlikeGameShopGridData>? itemLayout = ItemLayout;
		Nullable val;
		if (itemLayout == null)
		{
			val = null;
		}
		else
		{
			RoverlikeGameShopGrid? layoutItemByKey = itemLayout.GetLayoutItemByKey(incId);
			if (layoutItemByKey == null)
			{
				val = null;
			}
			else
			{
				UUIExtendToggle? itemGridExtendToggle = layoutItemByKey.GetItemGridExtendToggle();
				val = ((itemGridExtendToggle != null) ? new Nullable(((ULGUIBehaviour)itemGridExtendToggle).RootUIComp) : ((Nullable)null));
			}
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault());
	}

	private RoverlikeGameShopGrid CreateShopGrid()
	{
		RoverlikeGameShopGrid roverlikeGameShopGrid = new RoverlikeGameShopGrid();
		roverlikeGameShopGrid.BindOnSelect(OnGridSelectFromLayout);
		return roverlikeGameShopGrid;
	}

	private void OnGridSelectFromLayout(IRoverlikeGameShopGridData data)
	{
		OnGridSelect?.Invoke(data);
	}

	protected override void OnBeforeDestroy()
	{
		OnGridSelect = null;
		OnGridsRefreshed = null;
	}
}
