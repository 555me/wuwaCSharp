using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleShopSkinTabView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EComponent
	{
		HorizontalLayout,
		Item
	}

	private int CurrentShopId;

	private int TabId;

	private GenericLayout<SkinItemContent, SkinItemContentData>? Layout;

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
		Layout = new GenericLayout<SkinItemContent, SkinItemContentData>((UUILayoutBase)(object)GetHorizontalLayout(0), OnCreateItem);
	}

	private SkinItemContent OnCreateItem()
	{
		return new SkinItemContent();
	}

	protected override void OnBeforeShow()
	{
		RefreshLayout();
	}

	private void RefreshLayout()
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)CurrentShopId, TabId);
		List<SkinItemContentData> list = new List<SkinItemContentData>();
		int count = payShopTabData.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopGoods data = payShopTabData[i];
			SkinItemContentData skinItemContentData = new SkinItemContentData();
			ShopSkinData shopSkinData = ShopSkinData.Create(data);
			skinItemContentData.ShopSkinData = shopSkinData;
			skinItemContentData.AllData = payShopTabData;
			list.Add(skinItemContentData);
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
	}

	public void RefreshView(object? @params)
	{
	}
}
