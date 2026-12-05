public interface IGameplayShopItemProxy : IGameplayShopItemBaseProxy
{
	GameplayShopTextData DiscountTextData { get; set; }

	bool DiscountItemVisible { get; set; }

	GameplayShopTextData LabelTextData { get; set; }

	bool LabelVisible { get; set; }

	GameplayShopTextData LeftTimeTextData { get; set; }

	bool LeftTimeItemVisible { get; set; }

	GameplayShopTextData ReSellTextData { get; set; }

	bool ReSellItemVisible { get; set; }

	GameplayShopTextData SoldOutTextData { get; set; }

	bool SoldOutItemVisible { get; set; }

	GameplayShopTextData LockTextData { get; set; }

	bool LockItemVisible { get; set; }

	bool TagNewItemVisible { get; set; }

	void OnBuyButtonClick();
}
