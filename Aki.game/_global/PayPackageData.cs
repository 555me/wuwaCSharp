using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Launcher.Platform.PlatformSdk;

public class PayPackageData
{
	private const string DEFAULTCURRENCYKEY = "Default";

	private string Name = "";

	private PayShopGoods? PayShopGoods;

	public int Id;

	public int PayId;

	public int OriPayId;

	public string OriAmount = "";

	public string OriProductId = "";

	public int ItemId;

	public int ItemCount;

	public int Sort;

	public int BuyLimit;

	public int BuyLimitGroup;

	public int BoughtCount;

	public string StageImage = "";

	public string ShowStageImage = "";

	public long BeginTime;

	public long EndTime;

	public long ShowEndTime;

	public long UpdateTime;

	public PayShopDefine.EPayShopUpdateType UpdateType;

	public string ProductId = "";

	public string Amount = "";

	public int TabId;

	public EPayGiftType Type = EPayGiftType.LimitGift;

	public bool IsLock;

	public bool IsCanBuy = true;

	public bool IsRemind;

	public int VersionGroupId;

	public int BuyCondition;

	public int CloudGameTime;

	public string CloudGameIcon = "";

	public string CloudGameDesc = "";

	public int LabelId;

	public long LastUpdateTime;

	public int PromotionShow;

	public Dictionary<string, int> CurrencyDiscountTags = new Dictionary<string, int>();

	public string DisclaimerText = "";

	public PayShopDefine.EPayShopTabType ShopId = PayShopDefine.EPayShopTabType.GiftBag;

	public bool NeedConsoleRulePrompt;

	public void Phrase(PayGiftInfo payGiftInfo)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected I4, but got Unknown
		Id = payGiftInfo.Id;
		PayId = payGiftInfo.PayId;
		OriPayId = payGiftInfo.OriPayId;
		OriAmount = payGiftInfo.OriAmount ?? "";
		OriProductId = payGiftInfo.OriProductId;
		ItemId = payGiftInfo.ItemId;
		ItemCount = payGiftInfo.ItemCount;
		Sort = payGiftInfo.Sort;
		BuyLimit = payGiftInfo.BuyLimit;
		BuyLimitGroup = payGiftInfo.BuyLimitGroup;
		BoughtCount = payGiftInfo.BoughtCount;
		StageImage = payGiftInfo.StageImage ?? "";
		ShowStageImage = payGiftInfo.ShowStageImage ?? "";
		BeginTime = payGiftInfo.BeginTime;
		EndTime = payGiftInfo.EndTime;
		ShowEndTime = payGiftInfo.ShowEndTime;
		UpdateTime = payGiftInfo.UpdateTime;
		LastUpdateTime = payGiftInfo.LastUpdateTime;
		UpdateType = (PayShopDefine.EPayShopUpdateType)payGiftInfo.UpdateType;
		ProductId = payGiftInfo.ProductId ?? "";
		Amount = payGiftInfo.Amount ?? "";
		TabId = payGiftInfo.TabId;
		Type = (EPayGiftType)payGiftInfo.Type;
		IsLock = payGiftInfo.Locked;
		IsCanBuy = payGiftInfo.IsCanBuy;
		IsRemind = payGiftInfo.IsRemind;
		VersionGroupId = payGiftInfo.VersionId;
		BuyCondition = payGiftInfo.BuyConditionId;
		CloudGameTime = payGiftInfo.CloudGameTime;
		CloudGameIcon = payGiftInfo.CloudGameIcon ?? "";
		CloudGameDesc = payGiftInfo.Desc ?? "";
		LabelId = payGiftInfo.Tag;
		PromotionShow = payGiftInfo.PromotionShow;
		NeedConsoleRulePrompt = payGiftInfo.NeedConsoleRulePrompt;
		CurrencyDiscountTags.Clear();
		foreach (KeyValuePair<string, int> currencyDiscountTag in payGiftInfo.CurrencyDiscountTags)
		{
			CurrencyDiscountTags.Add(currencyDiscountTag.Key, currencyDiscountTag.Value);
		}
		DisclaimerText = payGiftInfo.ComplianceDetail;
		ShopId = ResolveShopId(payGiftInfo.ShopId);
		CalculateGoodsName();
		if (PayShopGoods == null)
		{
			PayShopGoods = new PayShopGoods(ShopId);
		}
		else
		{
			PayShopGoods.SetPayShopId(ShopId);
		}
		PayShopGoods.SetGoodsData(ConvertToPayShopGoodsData());
		PayShopGoods.SetPayGiftId(Id);
		if (ShowInSkinTab())
		{
			PayShopGoods.GetGoodsData()?.SetShowAfterSoldOut(show: true);
		}
	}

	private PayShopDefine.EPayShopTabType ResolveShopId(int rawShopId)
	{
		switch (rawShopId)
		{
		case 0:
			return PayShopDefine.EPayShopTabType.GiftBag;
		case 3:
		case 6:
		case 7:
			return (PayShopDefine.EPayShopTabType)rawShopId;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("Proto_ShopId", rawShopId);
			instance.Error((ELogModule)67, (ELogAuthor)96, "[礼包商店区分] PayPackageData unknown Proto_ShopId, fallback to GiftBag", (ReadOnlySpan<(string, object)>)buffer);
			return PayShopDefine.EPayShopTabType.GiftBag;
		}
		}
	}

	private void CalculateGoodsName()
	{
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(ItemId);
		if (itemConfigData != null)
		{
			Name = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
		}
		if (ItemCount > 1)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("GoodsName"), (string)null);
			Name = StringUtils.Format(localTextNew, new string[2]
			{
				Name,
				ItemCount.ToString()
			});
		}
	}

	public bool ShowInShop()
	{
		if (Type != EPayGiftType.BattlePass && !ShowInSkinTab() && Type != EPayGiftType.RegressBp)
		{
			return Type != EPayGiftType.WeekCard;
		}
		return false;
	}

	public bool ShowInSkinTab()
	{
		PayShopGoods payShopGoods = PayShopGoods;
		if (payShopGoods == null)
		{
			return false;
		}
		if (Type == EPayGiftType.CdkGift)
		{
			return false;
		}
		if (!payShopGoods.CheckIfRoleSkinGoods() && !payShopGoods.CheckIfFlySkinGoods() && !payShopGoods.CheckIfMotorSkinGoods() && !payShopGoods.CheckIfOrnamentGoods())
		{
			return payShopGoods.CheckIfMechaSkinGoods();
		}
		return true;
	}

	public string GetName()
	{
		return Name;
	}

	public PayShopGoods? GetPayShopGoods()
	{
		return PayShopGoods;
	}

	public int GetDiscount()
	{
		string queryProductCurrency = KuroSdkModel.Instance.GetQueryProductCurrency(PayId.ToString());
		if (CurrencyDiscountTags.TryGetValue(queryProductCurrency, out var value))
		{
			return value;
		}
		if (CurrencyDiscountTags.TryGetValue("Default", out var value2))
		{
			return value2;
		}
		return 0;
	}

	public bool HasDiscount()
	{
		return GetDiscount() > 0;
	}

	private PayShopGoodsData ConvertToPayShopGoodsData()
	{
		PayShopGoodsData payShopGoodsData = new PayShopGoodsData();
		payShopGoodsData.PhraseFromPayPackageData(this);
		return payShopGoodsData;
	}

	public bool CanShowInShopTab()
	{
		if (PlatformSdkManagerNew.Instance.GetPlatformSdk().NeedConfirmSdkProductInfo() && PayItemModel.Instance.GetProductInfoByGoodsId(ProductId) == null)
		{
			return false;
		}
		return true;
	}
}
