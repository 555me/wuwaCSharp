using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingCodeKeyListItem : GridProxyAbstract<List<GolemHackingCodeGridInfo>>
{
	private enum EDefine
	{
		PanelKeyGroup,
		BtnCodeKey
	}

	protected GolemHackingGameProxy Proxy;

	protected GenericLayout<GolemHackingCodeKeyItem, GolemHackingCodeGridInfo> Layout;

	public GolemHackingCodeKeyListItem(GolemHackingGameProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<GolemHackingCodeKeyItem, GolemHackingCodeGridInfo>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateItem);
	}

	public override void Refresh(List<GolemHackingCodeGridInfo> data, bool isSelected, int gridIndex)
	{
		Layout.RefreshByData(data);
	}

	private GolemHackingCodeKeyItem CreateItem()
	{
		return new GolemHackingCodeKeyItem(Proxy);
	}

	public void OnMatrixHover(int curIndex, string value)
	{
		Layout.GetLayoutItemByIndex(curIndex)?.OnMatrixHover(value);
	}

	public void OnMatrixUnHover()
	{
		foreach (GolemHackingCodeKeyItem layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnMatrixUnHover();
		}
	}
}
