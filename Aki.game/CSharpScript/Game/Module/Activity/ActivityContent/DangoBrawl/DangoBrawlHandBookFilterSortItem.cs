using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookFilterSortItem : UiPanelBase
{
	private enum EItemComponent
	{
		PnlGridBase,
		TogBrawlSort,
		TxtTitle,
		PnlGridBaseSelect,
		TogBrawlSortAll,
		TogBrawlSortInv
	}

	private readonly List<int> SelectedSortItemList = new List<int>();

	public Action<List<int>>? OnClickSortList;

	private GenericLayout<DangoBrawlHandBookFilterSortSelectItem, int>? SortSelectLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIGridLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SortSelectLayout = new GenericLayout<DangoBrawlHandBookFilterSortSelectItem, int>((UUILayoutBase)(object)GetGridLayout(0), CreateSelectItem);
		RefreshSortItem();
	}

	public void SetSelectedIds(IReadOnlyList<int> ids)
	{
		SelectedSortItemList.Clear();
		SelectedSortItemList.AddRange(ids);
		RefreshSortItem();
	}

	public void ResetSelection()
	{
		SelectedSortItemList.Clear();
		RefreshSortItem();
	}

	public List<int> GetSelectedIds()
	{
		return SelectedSortItemList;
	}

	private DangoBrawlHandBookFilterSortSelectItem CreateSelectItem()
	{
		return new DangoBrawlHandBookFilterSortSelectItem
		{
			OnClickSortSelect = OnClickSortItem,
			IsSelectedCheck = IsSortItemSelected
		};
	}

	private bool IsSortItemSelected(int itemId)
	{
		return SelectedSortItemList.Contains(itemId);
	}

	private void RefreshSortItem()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DangoBrawlOccupation> occupationConfigList = DangoBrawlConfig.Instance.GetOccupationConfigList();
		List<int> list = new List<int>();
		foreach (DangoBrawlOccupation item in occupationConfigList)
		{
			DangoBrawlOccupation current = item;
			list.Add(current.Id);
		}
		SortSelectLayout?.RefreshByData(list);
	}

	private void OnClickSortItem(int itemId)
	{
		if (SelectedSortItemList.Contains(itemId))
		{
			SelectedSortItemList.Remove(itemId);
		}
		else
		{
			SelectedSortItemList.Add(itemId);
		}
		OnClickSortList?.Invoke(SelectedSortItemList);
	}
}
