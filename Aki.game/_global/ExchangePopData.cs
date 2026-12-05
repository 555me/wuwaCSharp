using System;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;

public class ExchangePopData : UiPopViewData
{
	public int GoodsId;

	public PayShopGoods? PayShopGoods;

	public string ShopItemResource = "";

	public Func<int>? GetMaxBuyCount;

	public Func<bool>? CheckIfCanBuy;
}
