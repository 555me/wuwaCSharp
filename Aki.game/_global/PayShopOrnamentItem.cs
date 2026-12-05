using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Ornament;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PayShopOrnamentItem : GridProxyAbstract<PayShopGoods>, IGiftDisplayItem
{
	private class EComponent
	{
		public const int OrnamentTexture = 0;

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
		ShopRoleOrnamentData shopRoleOrnamentData = ShopRoleOrnamentData.Create(data);
		RoleOrnamentData roleOrnamentData = RoleOrnamentModel.Instance.GetRoleOrnamentData(shopRoleOrnamentData.GetItemId());
		SetTextureByPath(roleOrnamentData.GetPreviewTextureInPop(), GetTexture(0));
		bool ifDirect = shopRoleOrnamentData.GetIfDirect();
		((UUIItem)GetTexture(1)).SetUIActive(!ifDirect);
		if (ifDirect)
		{
			string directPriceText = shopRoleOrnamentData.GetDirectPriceText();
			GetText(2).SetText(directPriceText, true);
			GetText(3).SetText("", true);
		}
		else
		{
			IPriceData priceData = shopRoleOrnamentData.GetPriceData();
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
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_ShopSkinBg");
		SetTextureByPath(resourcePath, GetTexture(5));
	}
}
