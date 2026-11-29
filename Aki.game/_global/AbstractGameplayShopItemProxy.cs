public abstract class AbstractGameplayShopItemProxy : AbstractGameplayShopBaseItemProxy, IGameplayShopItemProxy, IGameplayShopItemBaseProxy
{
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

	public abstract void OnBuyButtonClick();
}
