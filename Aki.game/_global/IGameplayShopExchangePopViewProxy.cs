using System.Collections.Generic;
using CSharpScript.Game.Ui;

public interface IGameplayShopExchangePopViewProxy
{
	object? ShopItemProxy { get; set; }

	int CurrencyId { get; set; }

	List<int> CurrencyIdList { get; set; }

	int Price { get; set; }

	GameplayShopTextData DescribeTextData { get; set; }

	bool TipTitleItemVisible { get; set; }

	bool LeftTimeItemVisible { get; set; }

	bool LeftTimeTextVisible { get; set; }

	GameplayShopTextData LeftTimeDescTextData { get; set; }

	GameplayShopTextData LeftTimeTextData { get; set; }

	bool LimitTextItemVisible { get; set; }

	GameplayShopTextData LimitTextData { get; set; }

	bool LockItemVisible { get; set; }

	GameplayShopTextData LockTextData { get; set; }

	int ReSellTime { get; set; }

	int BuyCount { get; set; }

	int MaxBuyCount { get; set; }

	string ExchangeTableTextId { get; set; }

	string? CurrencyItemResourceId { get; set; }

	string ShopItemResource { get; set; }

	void OnConfirmButtonClick(int viewId);

	bool CheckConfirmButtonCanInteract();

	UiPanelBase ShopItemCreate();

	void ShopItemRefresh();

	bool CheckMoneyEnough();

	void OnResellTimeRefresh();
}
