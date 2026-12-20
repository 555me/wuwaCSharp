using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FlySkinItemContent : GridProxyAbstract<FlySkinItemContentData>
{
	private enum ESkinItemComponent
	{
		BuyButton = 0,
		RoleTexture = 1,
		TextureWeapon = 2,
		BuyLimitText = 3,
		SubNameText = 4,
		NowPrice = 5,
		BeforePrice = 6,
		DiscountItem = 7,
		DiscountText = 8,
		TimeText = 9,
		BuyItemIcon = 10,
		LimitBuyItem = 11,
		FinishBuyItem = 12,
		NewItem = 13,
		TextureBg = 14,
		TextureTopBg = 15,
		EffectBItem = 16,
		EffectAItem = 17,
		ExtraItemRoot = 21,
		TextureExtraReward = 22,
		TextExtraReward = 23,
		ItemTypeIcon = 25,
		TextureTypeIcon = 26,
		ItemExtraReward = 27
	}

	private FlySkinItemContentData? CurrentShopFlySkinData;

	private int CurrentIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUITexture)),
			(23, typeof(UUIText)),
			(25, typeof(UUIItem)),
			(26, typeof(UUITexture)),
			(27, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBuyButton)) };
	}

	private void OnClickBuyButton()
	{
		List<PayShopGoods> allData = CurrentShopFlySkinData.AllData;
		List<ShopFlySkinData> list = new List<ShopFlySkinData>();
		int count = allData.Count;
		for (int i = 0; i < count; i++)
		{
			ShopFlySkinData item = ShopFlySkinData.Create(allData[i]);
			list.Add(item);
		}
		FlySkinBuyDetailViewData flySkinBuyDetailViewData = FlySkinBuyDetailViewData.Create(list);
		flySkinBuyDetailViewData.SetIndex(CurrentIndex);
		flySkinBuyDetailViewData.SetPreviewTitle("FlySkinShopTitle_Text");
		PayShopGoods payShopGoods = list[CurrentIndex].GetPayShopGoods();
		OnClickPayShopItemLogEvent onClickPayShopItemLogEvent = new OnClickPayShopItemLogEvent();
		onClickPayShopItemLogEvent.i_id = payShopGoods.GetGoodsId();
		onClickPayShopItemLogEvent.i_shop_id = (int)payShopGoods.PayShopId;
		onClickPayShopItemLogEvent.i_tab_id = payShopGoods.GetGoodsData().TabId;
		LogReportController.Instance.LogReport(onClickPayShopItemLogEvent);
		UiManager.Instance.OpenView(EUiViewName.FlySkinBuyDetailView, flySkinBuyDetailViewData);
		PayShopController.Instance.SendSkinTabGiftClickLogData(payShopGoods.GetGoodsId(), (int)payShopGoods.PayShopId, payShopGoods.GetGoodsData().TabId, payShopGoods.IfPayGift());
	}

	public override void Refresh(FlySkinItemContentData data, bool isSelected, int gridIndex)
	{
		ShopFlySkinData shopFlySkinData = data.ShopFlySkinData;
		CurrentShopFlySkinData = data;
		CurrentIndex = gridIndex;
		RefreshRoleTexture(shopFlySkinData);
		RefreshWeaponTexture();
		RefreshBuyLimitText(shopFlySkinData);
		RefreshSubNameText(shopFlySkinData);
		RefreshNowPriceText(shopFlySkinData);
		RefreshSourcePriceText(shopFlySkinData);
		RefreshDiscountTimeText(shopFlySkinData);
		RefreshDiscountText(shopFlySkinData);
		RefreshBuyItemIcon(shopFlySkinData);
		RefreshBuyLimitItemState(shopFlySkinData);
		RefreshFinishBuyItemState(shopFlySkinData);
		RefreshRedDotState(shopFlySkinData);
		RefreshTextureBg(shopFlySkinData);
		RefreshTextureTopBg(shopFlySkinData);
		RefreshEffectItem(shopFlySkinData);
		RefreshExtraReward(shopFlySkinData);
	}

	private void RefreshEffectItem(ShopFlySkinData data)
	{
		bool uIActive = data.GetFlySkinData().GetSkinGrade() == 1;
		GetItem(17).SetUIActive(uIActive);
		GetItem(16).SetUIActive(uIActive);
	}

	private void RefreshRedDotState(ShopFlySkinData data)
	{
		bool ifNeedRemind = data.GetCurrentGoodsData().GetIfNeedRemind();
		GetItem(13).SetUIActive(ifNeedRemind);
	}

	private void RefreshBuyLimitItemState(ShopFlySkinData data)
	{
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(11).SetUIActive(ifCanBuy);
	}

	private void RefreshFinishBuyItemState(ShopFlySkinData data)
	{
		bool uIActive = !data.GetIfCanBuy();
		GetItem(12).SetUIActive(uIActive);
	}

	private void RefreshRoleTexture(ShopFlySkinData data)
	{
		string previewTextureInPayShop = data.GetPreviewTextureInPayShop();
		SetTextureByPath(previewTextureInPayShop, GetTexture(1));
	}

	private void RefreshWeaponTexture()
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void RefreshSourcePriceText(ShopFlySkinData? data)
	{
		if (data == null)
		{
			GetText(6).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			return;
		}
		int? originalPrice = data.GetPriceData().OriginalPrice;
		if (!originalPrice.HasValue)
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(6)).SetUIActive(true);
		GetText(6).SetText("<s>" + originalPrice + "</s>", true);
	}

	private void RefreshNowPriceText(ShopFlySkinData? data)
	{
		if (data == null)
		{
			GetText(5).SetText("", true);
		}
		else if (data.GetIfDirect())
		{
			string directPriceText = data.GetDirectPriceText();
			GetText(5).SetText(directPriceText, true);
		}
		else
		{
			int nowPrice = data.GetPriceData().NowPrice;
			GetText(5).SetText(nowPrice.ToString(), true);
		}
	}

	private void RefreshBuyItemIcon(ShopFlySkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(10)).SetUIActive(false);
			return;
		}
		bool ifDirect = data.GetIfDirect();
		((UUIItem)GetTexture(10)).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = data.GetPriceData();
			SetItemIcon(GetTexture(10), priceData.CurrencyId);
		}
	}

	private void RefreshBuyLimitText(ShopFlySkinData data)
	{
		string shopTipsText = data.GetPayShopGoods().GetShopTipsText();
		GetText(3).SetText(shopTipsText, true);
	}

	private void RefreshSubNameText(ShopFlySkinData data)
	{
		string name = data.GetPayShopGoods().GetItemData().Name;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), name);
	}

	private void RefreshDiscountTimeText(ShopFlySkinData? data)
	{
		if (data == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		object discountTimeData = data.GetDiscountTimeData();
		if (discountTimeData == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		GetItem(7).SetUIActive(true);
		UUIText text = GetText(9);
		if (discountTimeData is string text2)
		{
			text.SetText(text2, true);
			return;
		}
		IRemainTime val = (IRemainTime)((discountTimeData is IRemainTime) ? discountTimeData : null);
		if (val != null)
		{
			LguiUtil.Instance.SetLocalText(text, val.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val.TimeValue));
		}
	}

	private void RefreshDiscountText(ShopFlySkinData? data)
	{
		if (data == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		string discountText = data.GetDiscountText();
		GetItem(7).SetUIActive(discountText != "");
		GetText(8).SetText(discountText, true);
	}

	private void RefreshTextureBg(ShopFlySkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(14)).SetUIActive(false);
			return;
		}
		string resourceId = ((data.GetFlySkinData().GetSkinGrade() == 1) ? "T_ShopRoleItemBg1" : "T_ShopRoleItemBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(14));
	}

	private void RefreshTextureTopBg(ShopFlySkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(15)).SetUIActive(false);
			return;
		}
		string resourceId = ((data.GetFlySkinData().GetSkinGrade() == 1) ? "T_ShopRoleItemTopBg1" : "T_ShopRoleItemTopBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(15));
	}

	private void RefreshExtraReward(ShopFlySkinData? data)
	{
		UUITexture texture = GetTexture(26);
		UUIItem? item = GetItem(25);
		((UUIItem)texture).SetUIActive(true);
		item.SetUIActive(true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_UiShopSkinIcon_Fly");
		SetTextureByPath(resourcePath, texture);
		UUIItem item2 = GetItem(21);
		if (data == null)
		{
			item2.SetUIActive(false);
			return;
		}
		List<TItem> otherReward = data.GetOtherReward();
		TItem? tItem = ((otherReward.Count > 0) ? new TItem?(otherReward[0]) : ((TItem?)null));
		if (!tItem.HasValue)
		{
			item2.SetUIActive(false);
			return;
		}
		int itemId = tItem.Value.ItemData.ItemId;
		int count = tItem.Value.Count;
		GetItem(27).SetUIActive(true);
		item2.SetUIActive(true);
		SetItemIcon(GetTexture(22), itemId);
		string text = $"x{count}";
		GetText(23).SetText(text, true);
	}
}
