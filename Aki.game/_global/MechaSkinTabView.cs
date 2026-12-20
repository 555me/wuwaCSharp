using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkinTabView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EComponent
	{
		HorizontalLayout,
		Item
	}

	private int CurrentShopId;

	private int TabId;

	private GenericLayout<MechaSkinItemContent, MechaSkinItemContentData>? Layout;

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
		Layout = new GenericLayout<MechaSkinItemContent, MechaSkinItemContentData>((UUILayoutBase)(object)GetHorizontalLayout(0), OnCreateItem);
	}

	private MechaSkinItemContent OnCreateItem()
	{
		return new MechaSkinItemContent();
	}

	protected override void OnBeforeShow()
	{
		RefreshLayout();
	}

	private void RefreshLayout()
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)CurrentShopId, TabId, isSort: false);
		List<MechaSkinItemContentData> list = new List<MechaSkinItemContentData>();
		int count = payShopTabData.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopGoods data = payShopTabData[i];
			MechaSkinItemContentData mechaSkinItemContentData = new MechaSkinItemContentData();
			ShopMechaSkinData shopMechaSkinData = ShopMechaSkinData.Create(data);
			mechaSkinItemContentData.ShopMechaSkinData = shopMechaSkinData;
			mechaSkinItemContentData.AllData = payShopTabData;
			list.Add(mechaSkinItemContentData);
		}
		list.Sort(CompareMechaSkinItems);
		payShopTabData.Clear();
		foreach (MechaSkinItemContentData item in list)
		{
			payShopTabData.Add(item.ShopMechaSkinData.GetCurrentGoodsData());
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
	}

	private int CompareMechaSkinItems(MechaSkinItemContentData a, MechaSkinItemContentData b)
	{
		ShopMechaSkinData shopMechaSkinData = a.ShopMechaSkinData;
		ShopMechaSkinData shopMechaSkinData2 = b.ShopMechaSkinData;
		int num = shopMechaSkinData2.GetIfCanBuy().CompareTo(shopMechaSkinData.GetIfCanBuy());
		if (num != 0)
		{
			return num;
		}
		PayShopGoods currentGoodsData = shopMechaSkinData.GetCurrentGoodsData();
		PayShopGoods currentGoodsData2 = shopMechaSkinData2.GetCurrentGoodsData();
		num = currentGoodsData2.HasDiscount().CompareTo(currentGoodsData.HasDiscount());
		if (num != 0)
		{
			return num;
		}
		bool value = currentGoodsData.GetGoodsData().EndTime > 0;
		num = (currentGoodsData2.GetGoodsData().EndTime > 0).CompareTo(value);
		if (num != 0)
		{
			return num;
		}
		num = GetMechaSkinSortPrice(currentGoodsData2).CompareTo(GetMechaSkinSortPrice(currentGoodsData));
		if (num != 0)
		{
			return num;
		}
		return currentGoodsData.GetGoodsId().CompareTo(currentGoodsData2.GetGoodsId());
	}

	private float GetMechaSkinSortPrice(PayShopGoods goods)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!goods.IsDirect())
		{
			return goods.GetPriceData().NowPrice;
		}
		if (float.TryParse(goods.GetGetPayGiftData()?.Amount, out var result))
		{
			return result;
		}
		Nullable payConf = PayItemConfig.Instance.GetPayConf(goods.GetGoodsData().Price.Id);
		if (!payConf.HasValue)
		{
			return -1f;
		}
		Pay valueOrDefault = payConf.GetValueOrDefault();
		return valueOrDefault.Amount;
	}

	public void RefreshView(object? @params)
	{
	}
}
