using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingMatrixVerticalPanel : GridProxyAbstract<List<GolemHackingGridInfo>>
{
	private enum EDefine
	{
		Layout,
		Item
	}

	public Action<int>? OnHoverCallback;

	public Action<int>? OnUnHoverCallback;

	public Action<int>? OnClickedCallback;

	protected GenericLayout<GolemHackingMatrixCodeButton, GolemHackingGridInfo> Layout;

	protected GolemHackingGameProxy Proxy;

	public GolemHackingMatrixVerticalPanel(GolemHackingGameProxy proxy)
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
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<GolemHackingMatrixCodeButton, GolemHackingGridInfo>((UUILayoutBase)(object)GetVerticalLayout(0), CreateGrid);
	}

	public override void Refresh(List<GolemHackingGridInfo> data, bool isSelected, int gridIndex)
	{
		Layout.RefreshByData(data);
	}

	public void OnCodeHover(string value)
	{
		foreach (GolemHackingMatrixCodeButton layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnCodeHover(value);
		}
	}

	public void OnCodeUnHover()
	{
		foreach (GolemHackingMatrixCodeButton layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnCodeUnHover();
		}
	}

	public void UpdateBtnActiveState()
	{
		foreach (GolemHackingMatrixCodeButton layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.UpdateBtnActiveState();
		}
	}

	public void OnUnHoverFakeHide(int indexFake, bool fadeAll = false)
	{
		List<GolemHackingMatrixCodeButton> layoutItemList = Layout.GetLayoutItemList();
		int realHoverIndex = Proxy.GetRealHoverIndex(indexFake, needCache: false);
		if (!fadeAll && indexFake == realHoverIndex)
		{
			return;
		}
		foreach (GolemHackingMatrixCodeButton item in layoutItemList)
		{
			if ((item.CurData.Index == realHoverIndex) | fadeAll)
			{
				item.SetHoverFakeVisibility(visible: false);
			}
		}
	}

	public void OnHoverFakeVisible(int indexFake)
	{
		List<GolemHackingMatrixCodeButton> layoutItemList = Layout.GetLayoutItemList();
		int realHoverIndex = Proxy.GetRealHoverIndex(indexFake, needCache: true);
		if (indexFake == realHoverIndex)
		{
			return;
		}
		foreach (GolemHackingMatrixCodeButton item in layoutItemList)
		{
			if (item.CurData.Index == realHoverIndex)
			{
				item.SetHoverFakeVisibility(visible: true);
			}
		}
	}

	public List<GolemHackingMatrixCodeButton> GetAllGrid()
	{
		return Layout.GetLayoutItemList();
	}

	public GolemHackingMatrixCodeButton? GetCodeButtonByIndex(int index)
	{
		foreach (GolemHackingMatrixCodeButton layoutItem in Layout.GetLayoutItemList())
		{
			if (layoutItem.CurData.Index == index)
			{
				return layoutItem;
			}
		}
		return null;
	}

	private GolemHackingMatrixCodeButton CreateGrid()
	{
		return new GolemHackingMatrixCodeButton(Proxy)
		{
			OnHoverCallback = OnHoverCallback,
			OnUnHoverCallback = OnUnHoverCallback,
			OnClickedCallback = OnClickedCallback
		};
	}
}
