using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopExchangePopViewProxy : CommonGameplayShopExchangePopViewProxy
{
	public new void UpdateFromPayShopGoods(PayShopGoods payShopGoods)
	{
		base.UpdateFromPayShopGoods(payShopGoods);
		UpdateMaxBuyCount();
		ApplyLeftTimePrefix();
	}

	public override void UpdateShopItemData()
	{
		if (GoodsData != null)
		{
			DangoBrawlExchangeShopItemProxy dangoBrawlExchangeShopItemProxy = new DangoBrawlExchangeShopItemProxy();
			dangoBrawlExchangeShopItemProxy.UpdateFromPayShopGoods(GoodsData);
			ShopItemProxy = dangoBrawlExchangeShopItemProxy;
			UpdateShopItemResource();
		}
	}

	public override void UpdateShopItemResource()
	{
		ShopItemResource = "UiItem_DangoBrawlActShopItem";
	}

	public override void UpdateTipTitleItem()
	{
		if (GoodsData == null || !GoodsData.IsLimitGoods())
		{
			TipTitleItemVisible = false;
			LimitTextItemVisible = false;
			return;
		}
		PayShopGoodsData goodsData = GoodsData.GetGoodsData();
		int num = goodsData.BuyLimit - goodsData.BoughtCount;
		string text = StringUtils.Format(TextConfig.Instance.GetMultiTextByKey("DangoBrawlGeneral_1011"), new string[2]
		{
			num.ToString(),
			goodsData.BuyLimit.ToString()
		});
		TipTitleItemVisible = !StringUtils.IsEmpty(text);
		LimitTextItemVisible = TipTitleItemVisible;
		if (LimitTextItemVisible)
		{
			LimitTextData.SetContent(text);
		}
	}

	public override UiPanelBase ShopItemCreate()
	{
		ShopItem = new DangoBrawlExchangeShopItem();
		return ShopItem;
	}

	public override void ShopItemRefresh()
	{
		if (ShopItem is DangoBrawlExchangeShopItem dangoBrawlExchangeShopItem && ShopItemProxy != null)
		{
			dangoBrawlExchangeShopItem.RefreshByData((DangoBrawlExchangeShopItemProxy)ShopItemProxy);
		}
	}

	private void UpdateMaxBuyCount()
	{
		if (GoodsData == null)
		{
			return;
		}
		PayShopGoodsData goodsData = GoodsData.GetGoodsData();
		if (goodsData != null)
		{
			int id = goodsData.Price.Id;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(id);
			int nowPrice = goodsData.GetNowPrice();
			int num = ((nowPrice > 0) ? (itemCountByConfigId / nowPrice) : int.MaxValue);
			int num2 = ((!goodsData.HasBuyLimit()) ? num : Math.Min(goodsData.GetRemainingCount(), num));
			if (goodsData.HasOnceBuyLimit())
			{
				num2 = Math.Min(num2, goodsData.OnceBuyLimit);
			}
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(goodsData.ItemId);
			InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(goodsData.ItemId);
			if (itemConfigData != null && itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem && Array.IndexOf(itemConfigData.ShowTypes, 30) >= 0)
			{
				num2 = 1;
			}
			if (itemConfigData != null && Array.IndexOf(itemConfigData.ShowTypes, 30) >= 0)
			{
				int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(goodsData.ItemId);
				int roleLeftResonantCountWithInventoryItem = RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(resonantItemRoleId[0]);
				roleLeftResonantCountWithInventoryItem = ((roleLeftResonantCountWithInventoryItem == 0) ? 1 : roleLeftResonantCountWithInventoryItem);
				num2 = ((num2 > roleLeftResonantCountWithInventoryItem) ? roleLeftResonantCountWithInventoryItem : num2);
			}
			MaxBuyCount = num2;
		}
	}

	private void ApplyLeftTimePrefix()
	{
		if (LeftTimeItemVisible)
		{
			string text = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null) ?? "";
			if (!StringUtils.IsEmpty(text) && !StringUtils.IsEmpty(LeftTimeTextData.Content))
			{
				LeftTimeTextData.SetContent(StringUtils.Format(text, new string[1] { LeftTimeTextData.Content }));
				LeftTimeTextVisible = true;
			}
		}
	}
}
