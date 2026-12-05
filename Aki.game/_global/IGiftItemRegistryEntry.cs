using System;
using CSharpScript.Game.Module.PayShop;

public class IGiftItemRegistryEntry
{
	public Func<PayShopGoods, bool> Check { get; set; }

	public string Resource { get; set; }

	public Func<IGiftDisplayItem> Create { get; set; }
}
