using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class GameplayShopExchangePopViewProxy : IGameplayShopExchangePopViewProxy
{
	public object? ShopItemProxy { get; set; }

	public int CurrencyId { get; set; }

	public List<int> CurrencyIdList { get; set; } = new List<int>();

	public int Price { get; set; }

	public GameplayShopTextData DescribeTextData { get; set; } = new GameplayShopTextData();

	public bool TipTitleItemVisible { get; set; }

	public bool LeftTimeItemVisible { get; set; }

	public bool LeftTimeTextVisible { get; set; }

	public GameplayShopTextData LeftTimeDescTextData { get; set; } = new GameplayShopTextData();

	public GameplayShopTextData LeftTimeTextData { get; set; } = new GameplayShopTextData();

	public bool LimitTextItemVisible { get; set; }

	public GameplayShopTextData LimitTextData { get; set; } = new GameplayShopTextData();

	public bool LockItemVisible { get; set; }

	public GameplayShopTextData LockTextData { get; set; } = new GameplayShopTextData();

	public int ReSellTime { get; set; }

	public int BuyCount { get; set; }

	public int MaxBuyCount { get; set; }

	public string ExchangeTableTextId { get; set; } = "";

	public string? CurrencyItemResourceId { get; set; }

	public string ShopItemResource { get; set; } = "";

	public virtual void OnConfirmButtonClick(int viewId)
	{
	}

	public virtual bool CheckConfirmButtonCanInteract()
	{
		return false;
	}

	public virtual UiPanelBase ShopItemCreate()
	{
		return null;
	}

	public virtual void ShopItemRefresh()
	{
	}

	public virtual bool CheckMoneyEnough()
	{
		return false;
	}

	public virtual void OnResellTimeRefresh()
	{
	}
}
