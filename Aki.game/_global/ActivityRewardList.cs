using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRewardList<TProxy, TData> : UiPanelBase where TProxy : class, IGridProxy<TData>
{
	private class EComponents
	{
		public const int BgTexture = 0;

		public const int Title = 1;

		public const int Layout = 2;

		public const int GridItem = 3;
	}

	private GenericLayout<TProxy, TData>? ItemLayout;

	private Func<TProxy>? GridProxyCreateFunction;

	public Func<TItem, bool>? ShowReceivedCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void InitGridLayout(Func<TProxy> gridProxyCreateFunction)
	{
		GridProxyCreateFunction = gridProxyCreateFunction;
		if (ItemLayout == null)
		{
			ItemLayout = new GenericLayout<TProxy, TData>((UUILayoutBase)(object)GetHorizontalLayout(2), GridProxyCreateFunction);
		}
	}

	public CommonItemSmallItemGrid InitCommonGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = ShowReceivedCallBack
		};
	}

	public void SetCommonTitle()
	{
		GetText(1).ShowTextNew("CollectActivity_reward");
	}

	public void SetTitleByTextId(string textId)
	{
		GetText(1).ShowTextNew(textId);
	}

	public void SetTitleByText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public UUITexture GetBgTexture()
	{
		return GetTexture(0);
	}

	public void RefreshItemLayout(IReadOnlyList<TData> dataList, Action? callBack = null)
	{
		ItemLayout.RefreshByData(dataList, callBack);
	}

	public TProxy[] GetLayoutItemList()
	{
		return ItemLayout.GetLayoutItemList().ToArray();
	}

	public void SetItemLayoutVisible(bool bVisible)
	{
		ItemLayout.SetActive(bVisible);
	}
}
