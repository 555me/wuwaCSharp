public abstract class AbstractGameplayShopBaseItemProxy : IGameplayShopItemBaseProxy
{
	public int CurrencyId { get; set; }

	public int ItemId { get; set; }

	public string QualitySpritePath { get; set; } = "";

	public string ItemTexturePath { get; set; } = "";

	public bool ItemTextureVisible { get; set; } = true;

	public virtual string BigItemIconTexturePath { get; set; } = "";

	public virtual bool BigItemIconVisible { get; set; }

	public GameplayShopTextData ItemNameTextData { get; set; } = new GameplayShopTextData();

	public bool TipsButtonVisible { get; set; }

	public bool BottomBgVisible { get; set; } = true;

	public GameplayShopTextData BuyLimitCountTextData { get; set; } = new GameplayShopTextData();

	public bool BuyLimitCountTextVisible { get; set; }

	public bool PriceItemVisible { get; set; } = true;

	public bool CurrencyIconVisible { get; set; } = true;

	public GameplayShopTextData NowPriceTextData { get; set; } = new GameplayShopTextData();

	public string NowPriceTextColor { get; set; } = "000000FF";

	public GameplayShopTextData OriginalPriceTextData { get; set; } = new GameplayShopTextData();

	public bool OriginalPriceVisible { get; set; }

	public GameplayShopTextData PriceTipsTextData { get; set; } = new GameplayShopTextData();

	public bool PriceTipsTextVisible { get; set; }

	public bool RedDotVisible { get; set; }

	public virtual bool ItemBgItemVisible { get; set; } = true;

	public bool RaycastTarget { get; set; } = true;

	public virtual void OnTipsButtonClick()
	{
	}
}
