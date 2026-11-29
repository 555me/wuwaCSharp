using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSettleItemPanel : UiPanelBase, IRoverlikeSettleSelectablePanel
{
	private class EComponents
	{
		public const int TxtNum = 0;

		public const int LayoutItem = 1;

		public const int SpoilsItem = 2;

		public const int ItemEmpty = 3;
	}

	private GenericLayout<RoverlikeEntrySmallGridItem, IRoverlikeEntrySmallGridData>? ItemLayout;

	private Action<int, int>? OnItemClick;

	public void BindOnItemClick(Action<int, int> callback)
	{
		OnItemClick = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<RoverlikeEntrySmallGridItem, IRoverlikeEntrySmallGridData>((UUILayoutBase)(object)GetGridLayout(1), CreateItemGrid);
	}

	public void Refresh(List<int> configIdList)
	{
		GetText(0).SetText(configIdList.Count.ToString(), true);
		List<IRoverlikeEntrySmallGridData> list = new List<IRoverlikeEntrySmallGridData>();
		foreach (int configId in configIdList)
		{
			RoverlikeEntrySmallGridData item = new RoverlikeEntrySmallGridData
			{
				ConfigId = configId,
				Type = (RoverRogueGainDataType)4
			};
			list.Add(item);
		}
		bool flag = list.Count > 0;
		ItemLayout?.SetActive(flag);
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			ItemLayout.RefreshByData(list, null, playGridAnim: true);
		}
	}

	public void SelectByKey(int key)
	{
		ItemLayout?.SelectGridProxyByKey(key);
	}

	public void ClearSelect()
	{
		ItemLayout?.DeselectCurrentGridProxy();
	}

	private RoverlikeEntrySmallGridItem CreateItemGrid()
	{
		RoverlikeEntrySmallGridItem roverlikeEntrySmallGridItem = new RoverlikeEntrySmallGridItem();
		roverlikeEntrySmallGridItem.BindOnItemClick(OnGridItemClick);
		return roverlikeEntrySmallGridItem;
	}

	private void OnGridItemClick(IRoverlikeEntrySmallGridData data, int key)
	{
		OnItemClick?.Invoke(data.ConfigId, key);
	}
}
