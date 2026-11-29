using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Ornament;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleShopOrnamentTabView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EComponent
	{
		HorizontalLayout,
		Item
	}

	private int CurrentShopId;

	private int TabId;

	private GenericLayout<OrnamentItemContent, OrnamentItemContentData>? Layout;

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
		Layout = new GenericLayout<OrnamentItemContent, OrnamentItemContentData>((UUILayoutBase)(object)GetHorizontalLayout(0), OnCreateItem);
	}

	private OrnamentItemContent OnCreateItem()
	{
		return new OrnamentItemContent();
	}

	protected override void OnBeforeShow()
	{
		RefreshLayout();
	}

	private void RefreshLayout()
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)CurrentShopId, TabId);
		List<OrnamentItemContentData> list = new List<OrnamentItemContentData>();
		int count = payShopTabData.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopGoods data = payShopTabData[i];
			OrnamentItemContentData ornamentItemContentData = new OrnamentItemContentData();
			ornamentItemContentData.ShopRoleOrnamentData = ShopRoleOrnamentData.Create(data);
			ornamentItemContentData.AllData = payShopTabData;
			list.Add(ornamentItemContentData);
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
	}

	public void RefreshView(object? @params)
	{
	}
}
