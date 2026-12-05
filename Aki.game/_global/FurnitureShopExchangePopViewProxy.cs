using CSharpScript.Game.Ui;

public class FurnitureShopExchangePopViewProxy : CommonGameplayShopExchangePopViewProxy
{
	public override void UpdateShopItemData()
	{
		if (GoodsData != null)
		{
			FurnitureShopExchangeItemProxy furnitureShopExchangeItemProxy = new FurnitureShopExchangeItemProxy();
			furnitureShopExchangeItemProxy.UpdateFromPayShopGoods(GoodsData);
			ShopItemProxy = furnitureShopExchangeItemProxy;
		}
	}

	public override void UpdateShopItemResource()
	{
		ShopItemResource = "PnlDIYShopItem";
	}

	public override UiPanelBase ShopItemCreate()
	{
		ShopItem = new FurnitureExchangeShopItem();
		return ShopItem;
	}

	public override void ShopItemRefresh()
	{
		if (ShopItem is FurnitureExchangeShopItem furnitureExchangeShopItem && ShopItemProxy != null)
		{
			furnitureExchangeShopItem.RefreshByData((FurnitureShopExchangeItemProxy)ShopItemProxy);
		}
	}

	public override void UpdateTipTitleItem()
	{
		TipTitleItemVisible = false;
	}
}
