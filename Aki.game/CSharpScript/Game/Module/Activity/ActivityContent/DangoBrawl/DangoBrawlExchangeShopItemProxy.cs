using CSharpScript.Game.Module.PayShop;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlExchangeShopItemProxy : DangoBrawlShopItemProxy
{
	public override void UpdateFromPayShopGoods(PayShopGoods payShopGoods)
	{
		base.UpdateFromPayShopGoods(payShopGoods);
		RaycastTarget = false;
		RedDotVisible = false;
	}
}
