using System;
using CSharpScript.Game.Module.PayShop;

public class PayShopItemBaseSt
{
	public int Id;

	public int Quality;

	public EItemQualityType QualityType;

	public int ItemId;

	public int ItemCount;

	public string ItemName;

	public bool IsDirect;

	public IPriceData? PriceData;

	public bool IfRechargeItem;

	public string StageImage;

	public string ShowStageImage;

	public int OnceBuyLimitCount;

	public Func<string>? GetShopTipsText;

	public Func<bool>? GetIfNeedShowDownTipsText;

	public Func<string?>? GetDownTipsText;

	public Func<string>? GetSpriteTextBgColor;

	public Func<string>? GetTextTipsColor;

	public Func<bool>? RedDotExistFunc;

	public Func<string>? GetDirectPriceTextFunc;

	public Func<double>? GachaAverageCount;

	public Func<string>? GachaPrice;

	private string CurrentLanguage;

	public PayShopItemBaseSt()
	{
		Id = 0;
		Quality = 0;
		ItemId = 0;
		ItemCount = 0;
		ItemName = "";
		IsDirect = false;
		PriceData = null;
		IfRechargeItem = false;
		StageImage = "";
		ShowStageImage = "";
		GetShopTipsText = null;
		GetIfNeedShowDownTipsText = null;
		GetDownTipsText = null;
		GetSpriteTextBgColor = null;
		GetTextTipsColor = null;
		RedDotExistFunc = null;
		GetDirectPriceTextFunc = null;
		GachaAverageCount = null;
		GachaPrice = null;
		CurrentLanguage = "";
	}

	public void Refresh(IPayShopUnionData data)
	{
		if (CurrentLanguage != LanguageSystem.Instance.PackageLanguage)
		{
			if (data is PayShopGoods data2)
			{
				PhraseFromPayItemData(data2);
			}
			else if (data is PayItemData data3)
			{
				PhrasePromPayItemData(data3);
			}
		}
	}

	public void PhraseFromPayItemData(PayShopGoods data)
	{
		Quality = data.GetItemData().Quality;
		QualityType = data.GetItemData().QualityType;
		ItemId = data.GetItemData().ItemId;
		ItemCount = data.GetGoodsData().ItemCount;
		ItemName = data.GetGoodsData().GetGoodsName(LanguageSystem.Instance.PackageLanguage);
		IsDirect = data.IsDirect();
		Id = data.GetGoodsData().Id;
		OnceBuyLimitCount = data.GetGoodsData().OnceBuyLimit;
		StageImage = data.GetGoodsData().StageImage;
		ShowStageImage = data.GetGoodsData().ShowStageImage;
		PriceData = data.GetPriceData();
		GetShopTipsText = data.GetShopTipsText;
		GetIfNeedShowDownTipsText = data.GetIfNeedShowDownTipsText;
		GetDownTipsText = data.GetDownTipsText;
		GetTextTipsColor = data.GetTextTipsColor;
		GetSpriteTextBgColor = data.GetSpriteTextBgColor;
		GetDirectPriceTextFunc = data.GetDirectPriceText;
		RedDotExistFunc = data.GetIfNeedRemind;
		CurrentLanguage = LanguageSystem.Instance.PackageLanguage;
	}

	public void PhrasePromPayItemData(PayItemData data)
	{
		Quality = data.GetQuality();
		QualityType = data.GetQualityType();
		ItemId = data.ItemId;
		ItemCount = data.ItemCount;
		StageImage = data.StageImage;
		ItemName = data.GetPayItemShowName();
		IsDirect = true;
		Id = data.PayItemId;
		if (IsDirect)
		{
			GetDirectPriceTextFunc = () => data.GetDirectPriceText();
		}
		IfRechargeItem = true;
		CurrentLanguage = LanguageSystem.Instance.PackageLanguage;
		GachaAverageCount = data.GetGachaAverageCount;
		GachaPrice = data.GetGachaAveragePriceText;
	}
}
