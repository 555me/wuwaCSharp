using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SkinItemContent : GridProxyAbstract<SkinItemContentData>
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
		ItemCoupon = 18,
		TextCoupon = 19,
		TextureCoupon = 20,
		DiscountTextRootItem = 24
	}

	private SkinItemContentData? CurrentShopSkinData;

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
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUITexture)),
			(24, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBuyButton)) };
	}

	private void OnClickBuyButton()
	{
		List<PayShopGoods> allData = CurrentShopSkinData.AllData;
		List<ShopSkinData> list = new List<ShopSkinData>();
		int count = allData.Count;
		for (int i = 0; i < count; i++)
		{
			ShopSkinData item = ShopSkinData.Create(allData[i]);
			list.Add(item);
		}
		SkinBuyDetailViewData skinBuyDetailViewData = SkinBuyDetailViewData.Create(list);
		skinBuyDetailViewData.SetIndex(CurrentIndex);
		skinBuyDetailViewData.SetPreviewTitle("RoleSkinShopTitle_Text");
		UiManager.Instance.OpenView(EUiViewName.SkinBuyDetailView, skinBuyDetailViewData);
		PayShopGoods currentGoodsData = list[CurrentIndex].GetCurrentGoodsData();
		PayShopController.Instance.SendSkinTabGiftClickLogData(currentGoodsData.GetGoodsId(), (int)currentGoodsData.PayShopId, currentGoodsData.GetGoodsData().TabId, currentGoodsData.IfPayGift());
	}

	public override void Refresh(SkinItemContentData data, bool isSelected, int gridIndex)
	{
		ShopSkinData shopSkinData = data.ShopSkinData;
		CurrentShopSkinData = data;
		CurrentIndex = gridIndex;
		RefreshRoleTexture(shopSkinData);
		RefreshWeaponTexture(shopSkinData);
		RefreshBuyLimitText(shopSkinData);
		RefreshSubNameText(shopSkinData);
		RefreshNowPriceText(shopSkinData);
		RefreshSourcePriceText(shopSkinData);
		RefreshDiscountTimeText(shopSkinData);
		RefreshDiscountText(shopSkinData);
		RefreshBuyItemIcon(shopSkinData);
		RefreshBuyLimitItemState(shopSkinData);
		RefreshFinishBuyItemState(shopSkinData);
		RefreshRedDotState(shopSkinData);
		RefreshTextureBg(shopSkinData);
		RefreshTextureTopBg(shopSkinData);
		RefreshEffectItem(shopSkinData);
		RefreshCouponItem(shopSkinData);
	}

	private void RefreshEffectItem(ShopSkinData data)
	{
		bool uIActive = data.GetRoleSkinData().GetSuitWeaponSkinId() > 0;
		GetItem(17).SetUIActive(uIActive);
		GetItem(16).SetUIActive(uIActive);
	}

	private void RefreshRedDotState(ShopSkinData data)
	{
		bool ifNeedRemind = data.GetCurrentGoodsData().GetIfNeedRemind();
		GetItem(13).SetUIActive(ifNeedRemind);
	}

	private void RefreshBuyLimitItemState(ShopSkinData data)
	{
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(11).SetUIActive(ifCanBuy);
	}

	private void RefreshFinishBuyItemState(ShopSkinData data)
	{
		bool uIActive = !data.GetIfCanBuy();
		GetItem(12).SetUIActive(uIActive);
	}

	private void RefreshRoleTexture(ShopSkinData data)
	{
		string payShopPreviewRoleTexturePath = data.GetPayShopPreviewRoleTexturePath();
		SetTextureByPath(payShopPreviewRoleTexturePath, GetTexture(1));
	}

	private void RefreshWeaponTexture(ShopSkinData data)
	{
		string payShopPreviewBuyRoleSuitWeaponTexturePath = data.GetPayShopPreviewBuyRoleSuitWeaponTexturePath();
		if (payShopPreviewBuyRoleSuitWeaponTexturePath == "")
		{
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		SetTextureByPath(payShopPreviewBuyRoleSuitWeaponTexturePath, GetTexture(2));
	}

	private void RefreshSourcePriceText(ShopSkinData? data)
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

	private void RefreshNowPriceText(ShopSkinData? data)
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

	private void RefreshBuyItemIcon(ShopSkinData? data)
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

	private void RefreshBuyLimitText(ShopSkinData data)
	{
		string shopTipsText = data.GetPayShopGoods().GetShopTipsText();
		GetText(3).SetText(shopTipsText, true);
	}

	private void RefreshSubNameText(ShopSkinData data)
	{
		string titleName = data.GetRoleSkinData().GetTitleName();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), titleName);
	}

	private void RefreshDiscountTimeText(ShopSkinData? data)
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
		if (discountTimeData is PayShowCountDownRemainTime<string> val)
		{
			text.SetText(val.Value, true);
		}
		else if (discountTimeData is PayShowCountDownRemainTime<IRemainTime> val2)
		{
			LguiUtil.Instance.SetLocalText(text, val2.Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.Value.TimeValue));
		}
	}

	private void RefreshDiscountText(ShopSkinData? data)
	{
		if (data == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		string discountText = data.GetDiscountText();
		GetItem(24).SetUIActive(discountText != "");
		GetText(8).SetText(discountText, true);
	}

	private void RefreshTextureBg(ShopSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(14)).SetUIActive(false);
			return;
		}
		string resourceId = ((data.GetRoleSkinData().GetSuitWeaponSkinId() > 0) ? "T_ShopRoleItemBg1" : "T_ShopRoleItemBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(14));
	}

	private void RefreshTextureTopBg(ShopSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(15)).SetUIActive(false);
			return;
		}
		string resourceId = ((data.GetRoleSkinData().GetSuitWeaponSkinId() > 0) ? "T_ShopRoleItemTopBg1" : "T_ShopRoleItemTopBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(15));
	}

	private void RefreshCouponItem(ShopSkinData? data)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			GetItem(18).SetUIActive(false);
			return;
		}
		CommonItemData availableCouponItem = data.GetCurrentGoodsData().GetAvailableCouponItem();
		if (availableCouponItem == null)
		{
			GetItem(18).SetUIActive(false);
			return;
		}
		GetItem(18).SetUIActive(true);
		int availableCouponDiscount = data.GetCurrentGoodsData().GetAvailableCouponDiscount();
		GetText(19).SetText($"-{availableCouponDiscount}", true);
		ItemInfo value = availableCouponItem.GetConfig().As<ItemInfo>().Value;
		SetTextureByPath(value.IconSmall, GetTexture(20));
	}
}
