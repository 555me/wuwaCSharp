using System;
using Aki.Config;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopItemProxy : CommonGameplayShopItemProxy
{
	private const string NormalColor = "3b3742";

	private const string RedColor = "9c4242";

	public float LimitCountAlpha = 0.7f;

	public int ActivityId;

	public string QualityTexturePath = "";

	public override void UpdatePriceData()
	{
		base.UpdatePriceData();
		if (GoodsData != null)
		{
			IPriceData priceData = GoodsData.GetPriceData();
			string nowPriceTextColor = "3b3742";
			if (priceData.OwnNumber() < priceData.NowPrice)
			{
				nowPriceTextColor = "9c4242";
			}
			NowPriceTextColor = nowPriceTextColor;
		}
	}

	public override void UpdateBuyLimitCountText()
	{
		if (GoodsData != null)
		{
			if (!GoodsData.IsLimitGoods())
			{
				BuyLimitCountTextVisible = false;
				return;
			}
			PayShopGoodsData goodsData = GoodsData.GetGoodsData();
			int num = goodsData.BuyLimit - goodsData.BoughtCount;
			string content = StringUtils.Format(TextConfig.Instance.GetMultiTextByKey("DangoBrawlGeneral_1011"), new string[2]
			{
				num.ToString(),
				goodsData.BuyLimit.ToString()
			});
			BuyLimitCountTextVisible = true;
			BuyLimitCountTextData.SetContent(content);
		}
	}

	public override void UpdateQualityData()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (GoodsData != null)
		{
			CSharpScript.Game.Module.PayShop.IItemData itemData = GoodsData.GetItemData();
			Nullable itemQualityConfigById = DangoBrawlConfig.Instance.GetItemQualityConfigById(itemData.Quality);
			if (itemQualityConfigById.HasValue)
			{
				DangoBrawlItemQuality value = itemQualityConfigById.Value;
				QualityTexturePath = value.ShopItemIcon;
			}
		}
	}

	public override void OnBuyButtonClick()
	{
		if (GoodsData != null)
		{
			DangoBrawlShopExchangePopViewProxy dangoBrawlShopExchangePopViewProxy = new DangoBrawlShopExchangePopViewProxy();
			dangoBrawlShopExchangePopViewProxy.UpdateFromPayShopGoods(GoodsData);
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlShopExchangePopView, dangoBrawlShopExchangePopViewProxy);
		}
	}
}
