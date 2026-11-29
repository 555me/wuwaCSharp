using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureShopItem : GridProxyAbstract<PayShopGoods>
{
	private class EChildType
	{
		public const int ShopItem = 0;

		public const int TextureBigIcon = 1;

		public const int SpriteQualityLight = 2;

		public const int PanelItemDescription = 3;

		public const int TextItemName = 4;

		public const int TextureCostIcon = 5;

		public const int TextCostNum = 6;

		public const int PanelWarning = 7;

		public const int TextWarning = 8;

		public const int PanelOut = 9;

		public const int TextOut = 10;

		public const int TextTime = 11;
	}

	private PayShopGoods Data;

	private PayShopItemBaseSt ItemBaseSt => Data?.ConvertToPayShopBaseSt();

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickShopItem));
		BtnBindInfo = list2;
	}

	public override void Refresh(PayShopGoods data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshTexture();
		RefreshQualityTexture();
		RefreshShopItemName();
		RefreshPrice();
		RefreshWarnState();
	}

	private void RefreshTexture()
	{
		PayShopItemBaseSt payShopItemBaseSt = Data.ConvertToPayShopBaseSt();
		UUITexture texture = GetTexture(1);
		if (payShopItemBaseSt.IfRechargeItem)
		{
			SetTextureByPath(payShopItemBaseSt.StageImage, texture);
		}
		else if (!string.IsNullOrEmpty(payShopItemBaseSt.ShowStageImage))
		{
			SetTextureByPath(payShopItemBaseSt.ShowStageImage, texture);
		}
		else
		{
			SetItemIcon(texture, payShopItemBaseSt.ItemId);
		}
	}

	private void RefreshQualityTexture()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		string itemQualityColor = InfrastructureConfig.Instance.GetItemQualityColor(ItemBaseSt.Quality);
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(FColor.FromHex(itemQualityColor));
		}
	}

	private void RefreshShopItemName()
	{
		GetText(4).SetText(ItemBaseSt.ItemName, true);
	}

	private void RefreshPrice()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(5);
		if (ItemBaseSt.IsDirect)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		IPriceData priceData = ItemBaseSt.PriceData;
		if (priceData.NowPrice == 0)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetItemIcon(texture, priceData.CurrencyId);
		UUIText text = GetText(6);
		text.SetText(priceData.NowPrice.ToString(), true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(80700004);
		bool flag = itemCountByConfigId < priceData.NowPrice;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	private void RefreshWarnState()
	{
		bool flag = !Data.IfCanBuy();
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		if (flag)
		{
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.SetText(Data.GetConditionLimitText(), true);
			}
		}
		else if (Data.IsSoldOut())
		{
			UUIItem? item3 = GetItem(9);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
		}
		UUIText? text2 = GetText(11);
		if (text2 != null)
		{
			text2.SetText(Data.GetBuyLimitText(), true);
		}
	}

	private void OnClickShopItem()
	{
		if (!Data.IfCanBuy())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("JijianTask_Rewardsunlocked");
		}
		else
		{
			PayShopController.Instance.OpenBuyViewByGoodsId(Data);
		}
	}
}
