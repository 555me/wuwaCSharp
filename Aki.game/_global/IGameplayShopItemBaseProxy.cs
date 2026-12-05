public interface IGameplayShopItemBaseProxy
{
	int CurrencyId { get; set; }

	int ItemId { get; set; }

	string QualitySpritePath { get; set; }

	string ItemTexturePath { get; set; }

	bool ItemTextureVisible { get; set; }

	string BigItemIconTexturePath { get; set; }

	bool BigItemIconVisible { get; set; }

	GameplayShopTextData ItemNameTextData { get; set; }

	bool TipsButtonVisible { get; set; }

	bool BottomBgVisible { get; set; }

	GameplayShopTextData BuyLimitCountTextData { get; set; }

	bool BuyLimitCountTextVisible { get; set; }

	bool PriceItemVisible { get; set; }

	bool CurrencyIconVisible { get; set; }

	GameplayShopTextData NowPriceTextData { get; set; }

	string NowPriceTextColor { get; set; }

	GameplayShopTextData OriginalPriceTextData { get; set; }

	bool OriginalPriceVisible { get; set; }

	GameplayShopTextData PriceTipsTextData { get; set; }

	bool PriceTipsTextVisible { get; set; }

	bool RedDotVisible { get; set; }

	bool ItemBgItemVisible { get; set; }

	bool RaycastTarget { get; set; }

	void OnTipsButtonClick();
}
