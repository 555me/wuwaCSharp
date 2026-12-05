using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteTipsItemPanel : UiPanelBase
{
	private GenericLayout<CommonItemSmallItemGridWrap, ItemRefreshData>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIGridLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGridWrap, ItemRefreshData>((UUILayoutBase)(object)GetGridLayout(0), InitGridItem);
	}

	private CommonItemSmallItemGridWrap InitGridItem()
	{
		return new CommonItemSmallItemGridWrap();
	}

	public void RefreshTitle(string textId)
	{
		GetText(2).ShowTextNew(textId);
	}

	public void RefreshItemPanel(List<ItemRefreshData> dataList)
	{
		ItemLayout.RefreshByData(dataList);
	}
}
