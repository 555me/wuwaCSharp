using CSharpScript.Game.Module.PayShop;

public class CommonGameplayShopItemProxy : AbstractGameplayShopItemProxy
{
	private const string NORMALCOLOR = "FFEF6FFF";

	private const string REDCOLOR = "F55E66FF";

	public PayShopGoods? GoodsData;

	public virtual void UpdatePriceData()
	{
		if (GoodsData != null)
		{
			IPriceData priceData = GoodsData.GetPriceData();
			CurrencyId = priceData.CurrencyId;
			string nowPriceTextColor = "FFEF6FFF";
			if (priceData.OwnNumber() < priceData.NowPrice)
			{
				nowPriceTextColor = "F55E66FF";
			}
			NowPriceTextColor = nowPriceTextColor;
			if (priceData.NowPrice == 0)
			{
				CurrencyIconVisible = false;
				NowPriceTextData.SetData(new TableTextArgNew("ShopDiscountLabel_4"));
			}
			else
			{
				CurrencyIconVisible = true;
				NowPriceTextData.SetContent(priceData.NowPrice.ToString());
			}
			int? originalPrice = priceData.OriginalPrice;
			OriginalPriceVisible = originalPrice.HasValue && priceData.InDiscountTime;
			if (OriginalPriceVisible)
			{
				OriginalPriceTextData.SetContent("<s>" + originalPrice + "</s>");
			}
		}
	}

	public virtual void UpdateItemName()
	{
		if (GoodsData != null)
		{
			ItemNameTextData.SetContent(GoodsData.GetGoodsData().GetGoodsName(LanguageSystem.Instance.PackageLanguage));
		}
	}

	public void UpdateDiscountData()
	{
		if (GoodsData != null)
		{
			DiscountItemVisible = GoodsData.HasDiscount();
			if (DiscountItemVisible)
			{
				DiscountTextData.SetContent(StringUtils.Format("-{0}%", new string[1] { GoodsData.GetDiscount().ToString() }));
			}
		}
	}

	public void UpdateLockData()
	{
		if (GoodsData != null)
		{
			LockItemVisible = !GoodsData.IfCanBuy();
			if (LockItemVisible)
			{
				LockTextData.SetData(new TableTextArgNew(GoodsData.GetConditionTextId()));
			}
		}
	}

	public virtual void UpdateSoldOutData()
	{
		if (GoodsData == null)
		{
			return;
		}
		SoldOutItemVisible = GoodsData.IsLimitGoods() && GoodsData.IsSoldOut();
		if (SoldOutItemVisible)
		{
			if (GoodsData.CheckIfMonthCardItem())
			{
				SoldOutTextData.SetData(new TableTextArgNew("MonthlyCardMax"));
			}
			else
			{
				SoldOutTextData.SetData(new TableTextArgNew("SoldOut"));
			}
		}
	}

	public virtual void UpdateQualityData()
	{
		if (GoodsData != null)
		{
			CSharpScript.Game.Module.PayShop.IItemData itemData = GoodsData.GetItemData();
			if (itemData != null)
			{
				string payShopItemQualitySpriteByItemIdAndQuality = PayShopModel.Instance.GetPayShopItemQualitySpriteByItemIdAndQuality(itemData.ItemId, itemData.Quality);
				QualitySpritePath = payShopItemQualitySpriteByItemIdAndQuality;
			}
		}
	}

	public virtual void UpdateItemIconData()
	{
		if (GoodsData != null)
		{
			ItemId = GoodsData.GetGoodsData().ItemId;
		}
	}

	public virtual void UpdateBuyLimitCountText()
	{
		if (GoodsData != null)
		{
			string shopTipsText = GoodsData.GetShopTipsText();
			if (shopTipsText != null && !StringUtils.IsEmpty(shopTipsText))
			{
				BuyLimitCountTextVisible = true;
				BuyLimitCountTextData.SetContent(shopTipsText);
			}
			else
			{
				BuyLimitCountTextVisible = false;
			}
		}
	}

	public virtual void UpdateRedDot()
	{
		if (GoodsData != null)
		{
			RedDotVisible = GoodsData.GetIfNeedRemind();
		}
	}

	public void UpdateLabel()
	{
		if (GoodsData != null)
		{
			int discountLabel = GoodsData.GetDiscountLabel();
			LabelVisible = discountLabel > 0 && GoodsData.InLabelShowTime();
			if (LabelVisible)
			{
				string shopDiscountLabel = PayShopConfig.Instance.GetShopDiscountLabel(discountLabel);
				LabelTextData.SetData(new TableTextArgNew(shopDiscountLabel));
			}
		}
	}

	public virtual void UpdateLeftTime()
	{
		if (GoodsData == null)
		{
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = GoodsData.GetCountDownData();
		EPayCountTimeType item = countDownData.Item1;
		IPayShowCountDownRemainTime item2 = countDownData.Item2;
		LeftTimeItemVisible = item2 != null && item != EPayCountTimeType.Resell;
		if (!LeftTimeItemVisible)
		{
			return;
		}
		if (item2 is PayShowCountDownRemainTime<string> val)
		{
			LeftTimeTextData.SetContent(val.Value);
			return;
		}
		IRemainTime val2 = (IRemainTime)(object)((item2 is IRemainTime) ? item2 : null);
		if (val2 != null)
		{
			LeftTimeTextData.SetData(new TableTextArgNew(val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue)));
		}
	}

	public void UpdateReSell()
	{
		if (GoodsData != null)
		{
			string resellText = GoodsData.GetResellText();
			ReSellItemVisible = resellText != null && !StringUtils.IsEmpty(resellText);
			if (ReSellItemVisible)
			{
				string textById = TextConfig.Instance.GetTextById(resellText);
				ReSellTextData.SetContent(textById);
			}
		}
	}

	public void UpdateRaycastTarget()
	{
		RaycastTarget = true;
	}

	public virtual void UpdateBottomBgVisible()
	{
		BottomBgVisible = true;
	}

	public override void OnBuyButtonClick()
	{
		if (GoodsData != null)
		{
			GameplayShopUtil.OpenExchangePopView(GoodsData);
		}
	}

	public virtual void UpdateFromPayShopGoods(PayShopGoods payShopGoods)
	{
		GoodsData = payShopGoods;
		UpdatePriceData();
		UpdateItemName();
		UpdateDiscountData();
		UpdateLockData();
		UpdateSoldOutData();
		UpdateQualityData();
		UpdateItemIconData();
		UpdateBuyLimitCountText();
		UpdateRedDot();
		UpdateLabel();
		UpdateLeftTime();
		UpdateReSell();
		UpdateRaycastTarget();
		UpdateBottomBgVisible();
	}
}
