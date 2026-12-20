using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TipsGetWayPanel : UiPanelBase
{
	private static class ETipsGetWayNode
	{
		public const int PanelLink = 0;

		public const int ButtonLink = 1;
	}

	private IGetWayItemData[]? GetWayData;

	private GenericLayout<TipsGetWayItem, IGetWayItemData> GetWayLayout;

	private UUIVerticalLayout PanelLink => GetVerticalLayout(0);

	public TipsGetWayPanel(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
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
		GetWayLayout = new GenericLayout<TipsGetWayItem, IGetWayItemData>((UUILayoutBase)(object)PanelLink, CreateGetWayGridProxy);
	}

	protected override void OnBeforeDestroy()
	{
		GetWayData = Array.Empty<IGetWayItemData>();
	}

	public void Refresh(IGetWayItemData[] data)
	{
		IGetWayItemData[] getWayData = NoLinq.OrderByDescendingThenByDescendingToList<IGetWayItemData, int, int>((IEnumerable<IGetWayItemData>)data, (Func<IGetWayItemData, int>)((IGetWayItemData getWayItemData) => getWayItemData.SortIndex), (Func<IGetWayItemData, int>)((IGetWayItemData getWayItemData) => getWayItemData.Id)).ToArray();
		GetWayData = getWayData;
		GetWayLayout.RefreshByData(GetWayData);
		SetActive(GetWayData.Length != 0);
	}

	private static TipsGetWayItem CreateGetWayGridProxy()
	{
		return new TipsGetWayItem();
	}
}
