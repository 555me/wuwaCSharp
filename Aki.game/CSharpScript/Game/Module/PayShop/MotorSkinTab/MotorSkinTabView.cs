using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PayShop.MotorSkinTab;

public class MotorSkinTabView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EComponent
	{
		GridLayout,
		Item
	}

	private int CurrentShopId;

	private int TabId;

	private LoopScrollView<SkinItemContent, SkinItemContentData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CurrentShopId = (int)(ExtraParams ?? ((object)0));
		TabId = (int)(Params ?? ((object)0));
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Layout = new LoopScrollView<SkinItemContent, SkinItemContentData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnCreateItem);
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
			ShopMotorSkinData shopMotorSkinData = ShopMotorSkinData.Create(data);
			skinItemContentData.ShopMotorSkinData = shopMotorSkinData;
			skinItemContentData.AllData = payShopTabData;
			list.Add(skinItemContentData);
		}
		Layout.RefreshByData(list, keepContentPosition: false, null, playGridAnim: true);
	}

	public void RefreshView(object? @params)
	{
	}
}
