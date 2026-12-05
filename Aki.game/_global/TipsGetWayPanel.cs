using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TipsGetWayPanel : UiPanelBase
{
	private class ETipsGetWayNode
	{
		public const int PanelLink = 0;

		public const int ButtonLink = 1;
	}

	private IGetWayItemData[]? GetWayData;

	private GenericLayoutNew<TipsGetWayItem>? GetWayLayout;

	public TipsGetWayPanel(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetWayLayout = new GenericLayoutNew<TipsGetWayItem>((UUILayoutBase)(object)GetVerticalLayout(0), RefreshGetWayInfo);
	}

	protected override void OnBeforeDestroy()
	{
		GetWayData = new IGetWayItemData[0];
	}

	public void Refresh(IGetWayItemData[] data)
	{
		IGetWayItemData[] array = new IGetWayItemData[data.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = data[i];
		}
		Array.Sort(array, (IGetWayItemData left, IGetWayItemData right) =>
		{
			int num = right.SortIndex.CompareTo(left.SortIndex);
			return (num == 0) ? right.Id.CompareTo(left.Id) : num;
		});
		GetWayData = array;
		GetWayLayout.RebuildLayoutByDataNew(GetWayData);
		SetActive(GetWayData.Length != 0);
	}

	private ILayoutItem<TipsGetWayItem> RefreshGetWayInfo(object data, UUIItem uiItem, int index)
	{
		TipsGetWayItem value = new TipsGetWayItem(uiItem, (IGetWayItemData)data);
		return new LayoutItem<TipsGetWayItem>
		{
			Key = index,
			Value = value
		};
	}
}
