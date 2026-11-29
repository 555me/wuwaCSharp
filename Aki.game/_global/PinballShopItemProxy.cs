using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;

public class PinballShopItemProxy : CommonGameplayShopItemProxy
{
	public override string BigItemIconTexturePath { get; set; } = "";

	public override bool BigItemIconVisible { get; set; }

	public override bool ItemBgItemVisible { get; set; } = true;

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

	public override void UpdateItemName()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (GoodsData == null)
		{
			return;
		}
		int num = GoodsData.GetGoodsData()?.ItemId ?? 0;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(num) == InventoryDefine.EItemDataType.PinballWeaponItem)
		{
			Nullable pinballWeaponConfigById = PinballConfig.Instance.GetPinballWeaponConfigById(num);
			if (pinballWeaponConfigById.HasValue)
			{
				GameplayShopTextData itemNameTextData = ItemNameTextData;
				PinballWeaponConfig value = pinballWeaponConfigById.Value;
				itemNameTextData.SetData(new TableTextArgNew(value.Name));
				return;
			}
		}
		base.UpdateItemName();
	}

	public new void UpdateBuyLimitCountText()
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

	public new void UpdateLabel()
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

	public new void UpdateRedDot()
	{
		if (GoodsData != null)
		{
			bool ifNeedRemind = GoodsData.GetIfNeedRemind();
			RedDotVisible = ifNeedRemind;
		}
	}

	public new void UpdateLeftTime()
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

	public new void UpdateReSell()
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

	public override void OnBuyButtonClick()
	{
		if (GoodsData != null)
		{
			PinballShopExchangePopViewProxy pinballShopExchangePopViewProxy = new PinballShopExchangePopViewProxy();
			pinballShopExchangePopViewProxy.UpdateFromPayShopGoods(GoodsData);
			UiManager.Instance.OpenView(EUiViewName.PinballExchangePopView, pinballShopExchangePopViewProxy);
		}
	}

	public override void UpdateFromPayShopGoods(PayShopGoods payShopGoods)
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
