using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PayShopSkinItem : GridProxyAbstract<PayShopGoods>, IGiftDisplayItem
{
	private class EComponent
	{
		public const int RoleTexture = 0;

		public const int BuyItemIcon = 1;

		public const int NowPrice = 2;

		public const int BeforePrice = 3;

		public const int SuitWeaponTexture = 4;

		public const int TextureBg = 5;

		public const int EffectAItem = 6;

		public const int EffectBItem = 7;
	}

	private ShopSkinData? ShopSkinData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(PayShopGoods? data, bool isSelected, int gridIndex)
	{
		ShopSkinData = global::ShopSkinData.Create(data);
		RefreshRoleIcon(ShopSkinData);
		RefreshBuyItemIcon(ShopSkinData);
		RefreshNowPriceText(ShopSkinData);
		RefreshSourcePriceText(ShopSkinData);
		RefreshSuitWeaponIcon(ShopSkinData);
		RefreshTextureBg(ShopSkinData);
		RefreshEffectItem(ShopSkinData);
	}

	private void RefreshEffectItem(ShopSkinData data)
	{
		bool uIActive = data.GetRoleSkinData().GetSuitWeaponSkinId() > 0;
		GetItem(6).SetUIActive(uIActive);
		GetItem(7).SetUIActive(uIActive);
	}

	private void RefreshRoleIcon(ShopSkinData? data)
	{
		SetTextureByPath(data.GetPayShopPreviewBuyRoleTexturePath(), GetTexture(0));
	}

	private void RefreshSuitWeaponIcon(ShopSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(4)).SetUIActive(false);
			return;
		}
		string payShopPreviewBuyRoleSuitWeaponTexturePath = data.GetPayShopPreviewBuyRoleSuitWeaponTexturePath();
		if (payShopPreviewBuyRoleSuitWeaponTexturePath == "" || payShopPreviewBuyRoleSuitWeaponTexturePath == null)
		{
			((UUIItem)GetTexture(4)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(4)).SetUIActive(true);
		SetTextureByPath(payShopPreviewBuyRoleSuitWeaponTexturePath, GetTexture(4));
	}

	private void RefreshBuyItemIcon(ShopSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
			return;
		}
		bool ifDirect = data.GetIfDirect();
		((UUIItem)GetTexture(1)).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = data.GetPriceData();
			SetItemIcon(GetTexture(1), priceData.CurrencyId);
		}
	}

	private void RefreshSourcePriceText(ShopSkinData? data)
	{
		if (data == null)
		{
			GetText(3).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			GetText(3).SetText("", true);
			return;
		}
		int? originalPrice = data.GetPriceData().OriginalPrice;
		if (!originalPrice.HasValue)
		{
			((UUIItem)GetText(3)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(3)).SetUIActive(true);
		GetText(3).SetText("<s>" + originalPrice + "</s>", true);
	}

	private void RefreshNowPriceText(ShopSkinData? data)
	{
		if (data == null)
		{
			GetText(2).SetText("", true);
		}
		else if (data.GetIfDirect())
		{
			string directPriceText = data.GetDirectPriceText();
			GetText(2).SetText(directPriceText, true);
		}
		else
		{
			int nowPrice = data.GetPriceData().NowPrice;
			GetText(2).SetText(nowPrice.ToString(), true);
		}
	}

	private void RefreshTextureBg(ShopSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(5)).SetUIActive(false);
			return;
		}
		string resourceId = ((data.GetRoleSkinData().GetSuitWeaponSkinId() > 0) ? "T_ShopSkinBg1" : "T_ShopSkinBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(5));
	}
}
