using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoViewTokenElement : MediumItemGridComponent
{
	private class ERogueInfoViewTokenElement
	{
		public const int Layout = 0;
	}

	private GenericLayout<CommonElementItem, int>? GenericLayout;

	protected override string GetResourceId()
	{
		return "UiItem_ItemRogueElement";
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnActivate()
	{
		GenericLayout = new GenericLayout<CommonElementItem, int>((UUILayoutBase)(object)GetVerticalLayout(0), CreateElement);
	}

	private CommonElementItem CreateElement()
	{
		return new CommonElementItem();
	}

	protected override void OnRefresh(object? param = null)
	{
		if (!(param is RogueGainEntry rogueGainEntry))
		{
			return;
		}
		List<ElementInfo> sortElementInfoArrayByCount = rogueGainEntry.GetSortElementInfoArrayByCount();
		if (sortElementInfoArrayByCount.Count > 0)
		{
			ElementInfo elementInfo = sortElementInfoArrayByCount[0];
			List<int> list = new List<int>();
			for (int i = 0; i < elementInfo.Count; i++)
			{
				list.Add(elementInfo.ElementId);
			}
			GenericLayout?.RefreshByData(list);
		}
	}
}
