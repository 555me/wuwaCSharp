public class GameplayShopItemProxy : IGameplayShopItemProxy, IGameplayShopItemBaseProxy
{
	public int CurrencyId { get; set; }

	public int ItemId { get; set; }

	public string QualitySpritePath { get; set; } = "";

	public string ItemTexturePath { get; set; } = "";

	public bool ItemTextureVisible { get; set; }

	public string BigItemIconTexturePath { get; set; } = "";

	public bool BigItemIconVisible { get; set; }

	public GameplayShopTextData ItemNameTextData { get; set; } = new GameplayShopTextData();

	public bool TipsButtonVisible { get; set; }

	public bool BottomBgVisible { get; set; }

	public GameplayShopTextData BuyLimitCountTextData { get; set; } = new GameplayShopTextData();

	public bool BuyLimitCountTextVisible { get; set; }

	public bool PriceItemVisible { get; set; }

	public bool CurrencyIconVisible { get; set; }

	public GameplayShopTextData NowPriceTextData { get; set; } = new GameplayShopTextData();

	public string NowPriceTextColor { get; set; } = "";

	public GameplayShopTextData OriginalPriceTextData { get; set; } = new GameplayShopTextData();

	public bool OriginalPriceVisible { get; set; }

	public GameplayShopTextData PriceTipsTextData { get; set; } = new GameplayShopTextData();

	public bool PriceTipsTextVisible { get; set; }

	public bool RedDotVisible { get; set; }

	public bool ItemBgItemVisible { get; set; }

	public bool RaycastTarget { get; set; }

	public GameplayShopTextData DiscountTextData { get; set; } = new GameplayShopTextData();

	public bool DiscountItemVisible { get; set; }

	public GameplayShopTextData LabelTextData { get; set; } = new GameplayShopTextData();

	public bool LabelVisible { get; set; }

	public GameplayShopTextData LeftTimeTextData { get; set; } = new GameplayShopTextData();

	public bool LeftTimeItemVisible { get; set; }

	public GameplayShopTextData ReSellTextData { get; set; } = new GameplayShopTextData();

	public bool ReSellItemVisible { get; set; }

	public GameplayShopTextData SoldOutTextData { get; set; } = new GameplayShopTextData();

	public bool SoldOutItemVisible { get; set; }

	public GameplayShopTextData LockTextData { get; set; } = new GameplayShopTextData();

	public bool LockItemVisible { get; set; }

	public bool TagNewItemVisible { get; set; }

	public virtual void OnTipsButtonClick()
	{
	}

	public virtual void OnBuyButtonClick()
	{
	}
}
