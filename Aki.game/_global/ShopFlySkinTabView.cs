using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShopFlySkinTabView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EComponent
	{
		HorizontalLayout,
		Item
	}

	private int CurrentShopId;

	private int TabId;

	private GenericLayout<FlySkinItemContent, FlySkinItemContentData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CurrentShopId = (int)(ExtraParams ?? ((object)0));
		TabId = (int)(Params ?? ((object)0));
		Layout = new GenericLayout<FlySkinItemContent, FlySkinItemContentData>((UUILayoutBase)(object)GetHorizontalLayout(0), OnCreateItem);
	}

	private FlySkinItemContent OnCreateItem()
	{
		return new FlySkinItemContent();
	}

	protected override void OnBeforeShow()
	{
		RefreshLayout();
	}

	private void RefreshLayout()
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)CurrentShopId, TabId);
		List<FlySkinItemContentData> list = new List<FlySkinItemContentData>();
		int count = payShopTabData.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopGoods data = payShopTabData[i];
			FlySkinItemContentData flySkinItemContentData = new FlySkinItemContentData();
			ShopFlySkinData shopFlySkinData = ShopFlySkinData.Create(data);
			flySkinItemContentData.ShopFlySkinData = shopFlySkinData;
			flySkinItemContentData.AllData = payShopTabData;
			list.Add(flySkinItemContentData);
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
	}

	public void RefreshView(object? @params)
	{
	}
}
