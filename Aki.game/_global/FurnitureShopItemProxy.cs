using CSharpScript.Game.Ui;

public class FurnitureShopItemProxy : CommonGameplayShopItemProxy
{
	public override void UpdateLeftTime()
	{
		LeftTimeItemVisible = false;
	}

	public override void UpdateBuyLimitCountText()
	{
		BuyLimitCountTextVisible = false;
	}

	public override void UpdateRedDot()
	{
		if (GoodsData != null)
		{
			RedDotVisible = FurnitureModel.Instance.CheckFurnitureShopItemRedDotByData(GoodsData);
		}
	}

	public override void OnBuyButtonClick()
	{
		if (GoodsData != null)
		{
			FurnitureShopExchangePopViewProxy furnitureShopExchangePopViewProxy = new FurnitureShopExchangePopViewProxy();
			furnitureShopExchangePopViewProxy.UpdateFromPayShopGoods(GoodsData);
			UiManager.Instance.OpenView(EUiViewName.GameplayExchangePopView, furnitureShopExchangePopViewProxy);
		}
	}
}
