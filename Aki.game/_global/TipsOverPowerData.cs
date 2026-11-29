using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;

public class TipsOverPowerData : ItemTipsData
{
	public TipsOverPowerData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.OverPower;
	}

	public PayShopGoods ConvertToPayShopGoods()
	{
		PayShopGoodsData payShopGoodsData = new PayShopGoodsData();
		payShopGoodsData.PhraseFromTempData(ConfigId, 0);
		PayShopGoods payShopGoods = new PayShopGoods(PayShopDefine.EPayShopTabType.None);
		payShopGoods.SetGoodsData(payShopGoodsData);
		return payShopGoods;
	}
}
