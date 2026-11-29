using Aki.Config;
using CSharpScript.Game.Module.PayShop;

public class FurnitureShopExchangeItemProxy
{
	public CommonGameplayExchangeShopItemProxy FurnitureShopItemProxy = new CommonGameplayExchangeShopItemProxy();

	public string AtmosphereText = "";

	public void UpdateFromPayShopGoods(PayShopGoods data)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FurnitureShopItemProxy.UpdateFromPayShopGoods(data);
		Furniture furnitureConfigByGoodsData = FurnitureModel.Instance.GetFurnitureConfigByGoodsData(data);
		AtmosphereText = furnitureConfigByGoodsData.Atmosphere.ToString();
	}
}
