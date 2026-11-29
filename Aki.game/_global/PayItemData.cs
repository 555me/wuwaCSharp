using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Launcher.Platform.PlatformSdk;

public class PayItemData : PayShopUnionData<PayItemData>
{
	private PayShopItemBaseSt? CachePayShopItemBaseSt;

	private int PayId;

	public string Amount;

	public string ProductId;

	public int PayItemId;

	public int ItemId;

	public int ItemCount;

	public int ShopItemQuality;

	public int BonusItemCount;

	public int SpecialBonusItemCount;

	public bool CanSpecialBonus;

	public string StageImage;

	public string DisclaimerText;

	public PayItemData()
	{
		CachePayShopItemBaseSt = null;
		PayId = 0;
		Amount = "";
		ProductId = "";
		PayItemId = 0;
		ItemId = 0;
		ItemCount = 0;
		BonusItemCount = 0;
		SpecialBonusItemCount = 0;
		CanSpecialBonus = false;
		StageImage = "";
		DisclaimerText = "";
	}

	public void Phrase(PayItemInfo payItem)
	{
		PayId = payItem.PayId;
		Amount = payItem.Amount;
		ProductId = payItem.ProductId;
		PayItemId = payItem.Id;
		ItemId = payItem.ItemId;
		ItemCount = payItem.ItemCount;
		ShopItemQuality = payItem.Quality;
		BonusItemCount = payItem.BonusItemCount;
		SpecialBonusItemCount = payItem.SpecialBonusItemCount;
		StageImage = payItem.StageImage;
		RechargeModel.Instance.SetRechargeInfo(PayId, Amount.ToString(), ProductId);
		CanSpecialBonus = payItem.CanSpecialBonus;
		DisclaimerText = payItem.ComplianceDetail;
		CachePayShopItemBaseSt = new PayShopItemBaseSt();
		CachePayShopItemBaseSt.PhrasePromPayItemData(this);
	}

	public PayShopItemBaseSt? ConvertPayItemDataToPayShopItemBaseSt()
	{
		CachePayShopItemBaseSt?.Refresh(this);
		return CachePayShopItemBaseSt;
	}

	public string GetPayItemShowName()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(InventoryConfig.Instance.GetItemConfigData(ItemId).Name, (string)null);
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("GoodsName"), (string)null), new string[2]
		{
			localTextNew,
			ItemCount.ToString()
		});
	}

	public string GetDirectPriceText()
	{
		string text = KuroSdkModel.Instance?.GetQueryProductShowPrice(PayId.ToString());
		if (text != null)
		{
			return text;
		}
		return PayItemConfig.Instance.GetPayShow(PayId);
	}

	public bool GetIfCanShow()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (((platformSdk != null) ? new bool?(platformSdk.NeedConfirmSdkProductInfo()) : ((bool?)null)) == true && PayItemModel.Instance.GetProductInfoByGoodsId(ProductId) == null)
		{
			return false;
		}
		return true;
	}

	public double GetGachaAverageCount()
	{
		int rechargeItemRate = PayItemConfig.Instance.GetRechargeItemRate();
		if (rechargeItemRate <= 0)
		{
			return 0.0;
		}
		return Math.Floor(GetRewardItemCount() / (float)rechargeItemRate * 10f) / 10.0;
	}

	public string GetGachaAveragePriceText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Pay value = PayItemConfig.Instance.GetPayConf(PayId).Value;
		double num = Math.Floor(value.Amount * 10000f) / 10000.0;
		int rechargeItemRate = PayItemConfig.Instance.GetRechargeItemRate();
		double value2 = Math.Ceiling(num / (double)(GetRewardItemCount() / (float)rechargeItemRate) * 100.0) / 100.0;
		string regionMainCurrency = PayItemConfig.Instance.GetRegionMainCurrency();
		return $"{value2}{regionMainCurrency}";
	}

	private float GetRewardItemCount()
	{
		if (CanSpecialBonus)
		{
			return ItemCount + SpecialBonusItemCount;
		}
		return ItemCount + BonusItemCount;
	}

	public bool GetIfShowTotalTopUpScore()
	{
		return TotalTopUpController.Instance.GetRechargeItemScore(PayItemId) > 0;
	}

	public int GetQuality()
	{
		if (ShopItemQuality > 0)
		{
			return ShopItemQuality;
		}
		return InventoryConfig.Instance.GetItemConfigData(ItemId)?.QualityId ?? 0;
	}

	public EItemQualityType GetQualityType()
	{
		if (ShopItemQuality > 0)
		{
			return EItemQualityType.PayShop;
		}
		return EItemQualityType.Item;
	}
}
