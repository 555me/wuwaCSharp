using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PayShopFlySkinItem : GridProxyAbstract<PayShopGoods>, IGiftDisplayItem
{
	private class EComponent
	{
		public const int FlySkinTexture = 0;

		public const int BuyItemIcon = 1;

		public const int NowPrice = 2;

		public const int BeforePrice = 3;

		public const int SuitWeaponTexture = 4;

		public const int TextureBg = 5;

		public const int EffectAItem = 6;

		public const int EffectBItem = 7;

		public const int SpriteMask = 8;

		public const int ItemWeaponPanel = 9;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(PayShopGoods? data, bool isSelected, int gridIndex)
	{
		ShopFlySkinData shopFlySkinData = ShopFlySkinData.Create(data);
		SetTextureByPath(shopFlySkinData.GetPreviewTextureInPop(), GetTexture(0));
		bool ifDirect = shopFlySkinData.GetIfDirect();
		((UUIItem)GetTexture(1)).SetUIActive(!ifDirect);
		if (ifDirect)
		{
			string directPriceText = shopFlySkinData.GetDirectPriceText();
			GetText(2).SetText(directPriceText, true);
			GetText(3).SetText("", true);
		}
		else
		{
			IPriceData priceData = shopFlySkinData.GetPriceData();
			SetItemIcon(GetTexture(1), priceData.CurrencyId);
			int nowPrice = priceData.NowPrice;
			GetText(2).SetText(nowPrice.ToString(), true);
			int? originalPrice = priceData.OriginalPrice;
			if (!originalPrice.HasValue)
			{
				((UUIItem)GetText(3)).SetUIActive(false);
			}
			else
			{
				((UUIItem)GetText(3)).SetUIActive(true);
				GetText(3).SetText("<s>" + originalPrice + "</s>", true);
			}
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		bool flag = shopFlySkinData.GetFlySkinData().GetSkinGrade() == 1;
		GetItem(6).SetUIActive(flag);
		GetItem(7).SetUIActive(flag);
		string resourceId = (flag ? "T_ShopSkinBg1" : "T_ShopSkinBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(5));
	}
}
