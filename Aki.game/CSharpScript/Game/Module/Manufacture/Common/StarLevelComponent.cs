using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class StarLevelComponent
{
	private readonly GenericLayoutNew<StarItem> StarLayout;

	public StarLevelComponent(UUILayoutBase layout)
	{
		StarLayout = new GenericLayoutNew<StarItem>(layout, OnCreateStarProxy);
	}

	private ILayoutItem<StarItem>? OnCreateStarProxy(object data, UUIItem uiItem, int index)
	{
		if (!(data is bool state))
		{
			return null;
		}
		StarItem starItem = new StarItem();
		starItem.CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		starItem.SetState(state);
		return new LayoutItem<StarItem>
		{
			Key = index,
			Value = starItem
		};
	}

	public void ShowLevel(int current, int max)
	{
		List<bool> list = new List<bool>(new bool[max]);
		for (int i = 0; i < current; i++)
		{
			list[i] = true;
		}
		StarLayout.RebuildLayoutByDataNew(list);
	}

	public void Clear()
	{
		StarLayout.ClearChildren();
	}
}
