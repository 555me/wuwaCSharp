using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSettleBlessingPanel : UiPanelBase, IRoverlikeSettleSelectablePanel
{
	private class EComponents
	{
		public const int TxtNum = 0;

		public const int LayoutBlessing = 1;

		public const int UiItemBlessingItem = 2;

		public const int ItemEmpty = 3;
	}

	private GenericLayout<RoverlikeBlessingSuitBlessItem, int>? BlessingLayout;

	private Action<int>? OnItemClick;

	public void BindOnItemClick(Action<int> callback)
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
		BlessingLayout = new GenericLayout<RoverlikeBlessingSuitBlessItem, int>((UUILayoutBase)(object)GetGridLayout(1), CreateBlessingItem);
	}

	public void Refresh(List<int> configIdList)
	{
		GetText(0).SetText(configIdList.Count.ToString(), true);
		bool flag = configIdList.Count > 0;
		BlessingLayout?.SetActive(flag);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (flag)
		{
			BlessingLayout.RefreshByData(configIdList, null, playGridAnim: true);
		}
	}

	public void SelectByKey(int key)
	{
		BlessingLayout?.SelectGridProxyByKey(key);
	}

	public void ClearSelect()
	{
		BlessingLayout?.DeselectCurrentGridProxy();
	}

	private RoverlikeBlessingSuitBlessItem CreateBlessingItem()
	{
		RoverlikeBlessingSuitBlessItem roverlikeBlessingSuitBlessItem = new RoverlikeBlessingSuitBlessItem();
		roverlikeBlessingSuitBlessItem.BindOnItemClick(OnGridItemClick);
		return roverlikeBlessingSuitBlessItem;
	}

	private void OnGridItemClick(int blessId)
	{
		OnItemClick?.Invoke(blessId);
	}
}
