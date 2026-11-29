using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonRecommendElementItem : UiPanelBase
{
	private enum EChildType
	{
		RecommendElementLayout
	}

	private IInstanceDungeonRecommendElementItem? ItemDataHandle;

	private GenericLayout<TowerElementItem, int>? ElementLayout;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ElementLayout = new GenericLayout<TowerElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateElementItem);
		if (ItemDataHandle != null)
		{
			RefreshItem(ItemDataHandle.Element);
		}
	}

	private TowerElementItem CreateElementItem()
	{
		return new TowerElementItem();
	}

	public void RefreshItem(List<int> element)
	{
		if (InAsyncLoading())
		{
			ItemDataHandle = new IInstanceDungeonRecommendElementItem
			{
				Element = element
			};
		}
		else
		{
			ElementLayout?.RefreshByData(element);
		}
	}
}
