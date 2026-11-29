using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;

public class CommonGameplayShopExchangePopViewProxy : AbstractGameplayShopExchangePopViewProxy
{
	protected PayShopGoods? GoodsData;

	public UiPanelBase? ShopItem;

	public virtual void UpdateShopItemData()
	{
		if (GoodsData != null)
		{
			CommonGameplayExchangeShopItemProxy commonGameplayExchangeShopItemProxy = new CommonGameplayExchangeShopItemProxy();
			commonGameplayExchangeShopItemProxy.UpdateFromPayShopGoods(GoodsData);
			ShopItemProxy = commonGameplayExchangeShopItemProxy;
			UpdateShopItemResource();
		}
	}

	public virtual void UpdateShopItemResource()
	{
		ShopItemResource = "UiItem_ShopItem";
	}

	public virtual void UpdateTipTitleItem()
	{
		if (GoodsData != null)
		{
			string buyLimitText = GoodsData.GetBuyLimitText();
			TipTitleItemVisible = !StringUtils.IsEmpty(buyLimitText);
		}
	}

	public void UpdateCurrency()
	{
		if (GoodsData != null)
		{
			int item = (CurrencyId = GoodsData.GetPriceData().CurrencyId);
			CurrencyIdList = new List<int> { item };
		}
	}

	public void UpdatePrice()
	{
		if (GoodsData != null)
		{
			int nowPrice = GoodsData.GetGoodsData().GetNowPrice();
			Price = nowPrice;
		}
	}

	public void UpdateDescribeText()
	{
		if (GoodsData != null)
		{
			TableTextArgNew data = new TableTextArgNew(InventoryConfig.Instance.GetItemConfigData(GoodsData.GetGoodsData().ItemId).AttributesDescription);
			DescribeTextData.SetData(data);
		}
	}

	public void UpdateLeftTime()
	{
		if (GoodsData == null)
		{
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = GoodsData.GetCountDownData();
		if (countDownData.Item3 == 0.0)
		{
			LeftTimeItemVisible = false;
			return;
		}
		LeftTimeTextVisible = countDownData.Item1 == EPayCountTimeType.NeverResell;
		if (LeftTimeTextVisible)
		{
			LeftTimeTextData.SetData(new TableTextArgNew("DownShopItem"));
		}
		IPayShowCountDownRemainTime item = countDownData.Item2;
		if (!(LeftTimeItemVisible = item != null))
		{
			return;
		}
		if (item is PayShowCountDownRemainTime<string> val)
		{
			LeftTimeTextData.SetContent(val.Value);
			return;
		}
		IRemainTime val2 = (IRemainTime)(object)((item is IRemainTime) ? item : null);
		if (val2 != null)
		{
			LeftTimeTextData.SetData(new TableTextArgNew(val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue)));
		}
	}

	public void UpdateLockData()
	{
		if (GoodsData == null)
		{
			return;
		}
		if (GoodsData.GetIfNeedExtraLimitText())
		{
			string extraLimitText = GoodsData.GetExtraLimitText();
			if (extraLimitText != null)
			{
				LockItemVisible = true;
				LockTextData.SetData(new TableTextArgNew(extraLimitText));
			}
			else
			{
				LockItemVisible = false;
			}
		}
		else if (!CheckMoneyEnough())
		{
			LockItemVisible = true;
			string exchangePopViewResellText = GoodsData.GetExchangePopViewResellText();
			if (!StringUtils.IsEmpty(exchangePopViewResellText))
			{
				LockTextData.SetData(new TableTextArgNew(exchangePopViewResellText));
				return;
			}
			string currencyName = GetCurrencyName();
			LockTextData.SetData(new TableTextArgNew("CurrencyNotEnough", new _003C_003Ez__ReadOnlySingleElementList<object>(currencyName)));
		}
		else if (GoodsData.GetCountDownData().Item2 == null)
		{
			LockItemVisible = false;
		}
		else
		{
			string exchangePopViewResellText2 = GoodsData.GetExchangePopViewResellText();
			if (!StringUtils.IsEmpty(exchangePopViewResellText2))
			{
				LockItemVisible = true;
				LockTextData.SetData(new TableTextArgNew(exchangePopViewResellText2));
			}
			else
			{
				LockItemVisible = false;
			}
		}
	}

	private string GetCurrencyName()
	{
		if (GoodsData == null)
		{
			return "";
		}
		int currencyId = GoodsData.GetPriceData().CurrencyId;
		return ConfigMultiTextLang.GetLocalTextNew(InventoryConfig.Instance.GetItemConfigData(currencyId).Name, (string)null) ?? "";
	}

	public void UpdateFromPayShopGoods(PayShopGoods payShopGoods)
	{
		GoodsData = payShopGoods;
		UpdateShopItemData();
		UpdateTipTitleItem();
		UpdateCurrency();
		UpdatePrice();
		UpdateDescribeText();
		UpdateLeftTime();
		UpdateLockData();
	}

	public override void OnConfirmButtonClick(int viewId)
	{
		if (GoodsData == null)
		{
			return;
		}
		if (!CheckMoneyEnough())
		{
			PayShopGoodsData goodsData = GoodsData.GetGoodsData();
			TableTextArgNew tableTextArgNew = new TableTextArgNew(InventoryConfig.Instance.GetItemConfigData(goodsData.Price.Id).Name);
			ScrollingTipsController.Instance.ShowTipsById("ShopResourceNotEnough", tableTextArgNew);
			return;
		}
		SendBuyRequest((bool buySuccess, List<ActivityBuyItem>? buyFailedItems) =>
		{
			if (buySuccess)
			{
				UiManager.Instance.CloseViewById(viewId);
			}
		});
	}

	protected void SendBuyRequest(Action<bool, List<ActivityBuyItem>?>? callBack = null)
	{
		if (GoodsData != null)
		{
			PayShopGoodsData goodsData = GoodsData.GetGoodsData();
			List<ActivityBuyItem> list = new List<ActivityBuyItem>();
			ActivityBuyItem val = ActivityBuyItem.Create();
			val.Id = goodsData.Id;
			val.Count = BuyCount;
			list.Add(val);
			PayShopController.Instance.ActivityPayShopBuyRequest(list, callBack);
		}
	}

	public override bool CheckConfirmButtonCanInteract()
	{
		if (GoodsData == null)
		{
			return false;
		}
		bool flag = GoodsData.IfCanBuy();
		bool enough = GoodsData.GetPriceData().Enough;
		bool flag2 = GoodsData.IsLocked();
		bool flag3 = GoodsData.IsSoldOut();
		if ((flag & enough) && !flag2)
		{
			return !flag3;
		}
		return false;
	}

	public override UiPanelBase ShopItemCreate()
	{
		ShopItem = new GameplayShopItem();
		return ShopItem;
	}

	public override void ShopItemRefresh()
	{
		if (ShopItem != null && ShopItemProxy != null)
		{
			(ShopItem as GameplayShopItem)?.RefreshByData((IGameplayShopItemProxy)ShopItemProxy);
		}
	}

	public override bool CheckMoneyEnough()
	{
		if (GoodsData == null)
		{
			return false;
		}
		PayShopGoodsData goodsData = GoodsData.GetGoodsData();
		int id = goodsData.Price.Id;
		return InventoryModel.Instance.GetItemCountByConfigId(id) >= goodsData.GetNowPrice() * BuyCount;
	}

	public override void OnResellTimeRefresh()
	{
	}
}
