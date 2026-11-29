using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingCabinItem : UiPanelBase
{
	private class EComponents
	{
		public const int Button = 0;

		public const int LayoutGridList = 1;

		public const int GridItem = 2;
	}

	protected GenericLayout<GridItem, int> Layout;

	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<GridItem, int>((UUILayoutBase)(object)GetGridLayout(1), CreateItem);
	}

	private GridItem CreateItem()
	{
		return new GridItem();
	}

	protected override void OnBeforeDestroy()
	{
		ButtonFunction = null;
	}

	private void ButtonClick()
	{
		ButtonFunction?.Invoke();
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void RefreshCabin()
	{
		List<List<int>> backpackPosDataDoublyList = DockyardModel.Instance.BackpackPosDataDoublyList;
		List<int> list = new List<int>();
		foreach (List<int> item in backpackPosDataDoublyList)
		{
			list.AddRange(item);
		}
		Layout.RefreshByData(list);
	}
}
