using CSharpScript.Game.Module.PayShop;

public class CommonGameplayExchangeShopItemProxy : CommonGameplayShopItemProxy
{
	public override void UpdateFromPayShopGoods(PayShopGoods data)
	{
		GoodsData = data;
		UpdateBottomBgVisible();
		UpdateRaycastTarget();
		UpdateRedDot();
		UpdatePriceData();
		UpdateItemName();
		UpdateQualityData();
		UpdateItemIconData();
		UpdateSoldOutData();
	}

	public new void UpdateBottomBgVisible()
	{
		BottomBgVisible = false;
	}

	public new void UpdateRaycastTarget()
	{
		RaycastTarget = false;
	}

	public new void UpdateRedDot()
	{
		RedDotVisible = false;
	}

	public new void UpdatePriceData()
	{
		PriceItemVisible = false;
	}

	public override void UpdateItemName()
	{
		if (GoodsData != null)
		{
			ItemNameTextData.SetContent(GoodsData.GetGoodsData().GetGoodsName(LanguageSystem.Instance.PackageLanguage));
		}
	}

	public override void UpdateQualityData()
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

	public override void UpdateItemIconData()
	{
		if (GoodsData != null)
		{
			ItemId = GoodsData.GetGoodsData().ItemId;
		}
	}

	public override void UpdateSoldOutData()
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
}
