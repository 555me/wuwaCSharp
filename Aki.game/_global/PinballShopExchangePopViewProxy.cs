using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Google.Protobuf;

public class PinballShopExchangePopViewProxy : AbstractGameplayShopExchangePopViewProxy
{
	protected PayShopGoods? GoodsData;

	public UiPanelBase? ShopItem;

	public void UpdateShopItemData()
	{
		if (GoodsData != null)
		{
			PinballExchangeShopItemProxy pinballExchangeShopItemProxy = new PinballExchangeShopItemProxy();
			pinballExchangeShopItemProxy.UpdateFromPayShopGoods(GoodsData);
			ShopItemProxy = pinballExchangeShopItemProxy;
		}
	}

	public void UpdateShopItemResource()
	{
		ShopItemResource = "UiItem_CatapultStoryShopItem";
	}

	public void UpdateTipTitleItem()
	{
		if (GoodsData != null)
		{
			string buyLimitText = GoodsData.GetBuyLimitText();
			TipTitleItemVisible = !StringUtils.IsEmpty(buyLimitText);
			if (TipTitleItemVisible)
			{
				LimitTextData.SetData(new TableTextArgNew(buyLimitText));
			}
		}
	}

	public void UpdateCurrency()
	{
		if (GoodsData != null)
		{
			int item = (CurrencyId = GoodsData.GetPriceData().CurrencyId);
			CurrencyIdList = new List<int> { item };
			CurrencyItemResourceId = "UiItem_CostBtn";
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
			string attributesDescription = InventoryConfig.Instance.GetItemConfigData(GoodsData.GetGoodsData().ItemId).AttributesDescription;
			DescribeTextData.SetData(new TableTextArgNew(attributesDescription));
		}
	}

	public void UpdateLeftTime()
	{
		LeftTimeItemVisible = false;
		LeftTimeTextVisible = false;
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

	public void UpdateLimitTextData()
	{
		if (GoodsData != null)
		{
			string buyLimitText = GoodsData.GetBuyLimitText();
			LimitTextItemVisible = !StringUtils.IsEmpty(buyLimitText);
			if (LimitTextItemVisible)
			{
				LimitTextData.SetContent(buyLimitText);
			}
		}
	}

	public void UpdateFromPayShopGoods(PayShopGoods payShopGoods)
	{
		GoodsData = payShopGoods;
		UpdateShopItemData();
		UpdateShopItemResource();
		UpdateTipTitleItem();
		UpdateCurrency();
		UpdatePrice();
		UpdateDescribeText();
		UpdateLeftTime();
		UpdateLimitTextData();
		UpdateLockData();
		UpdateMaxBuyCount();
		UpdateExchangeTableTextId();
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
		if (GoodsData == null)
		{
			return;
		}
		PayShopGoodsData goodsData = GoodsData.GetGoodsData();
		PayShopBuyRequest val = PayShopBuyRequest.Create();
		val.Id = goodsData.Id;
		val.Count = BuyCount;
		val.Version = PayShopModel.Instance.Version;
		Net.Instance.Call((ERequestMessageId)28780, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			PayShopBuyResponse val2 = (PayShopBuyResponse)msg;
			if (val2 == null)
			{
				callBack?.Invoke(arg1: false, null);
			}
			else if ((int)val2.ErrorCode == 0)
			{
				PayShopModel.Instance.UpdatePayShopGoodsCount(val2.Id, val2.Count);
				List<ActivityBuyItem> p = new List<ActivityBuyItem>
				{
					new ActivityBuyItem
					{
						Id = val2.Id,
						Count = val2.Count
					}
				};
				EventSystem.Instance.Emit(EEventName.ActivityPayShopGoodsBuy, goodsData.ShopId, (IReadOnlyList<ActivityBuyItem>)p, PayShopModel.Instance.Version);
				EventSystem.Instance.Emit(EEventName.PayShopGoodsBuy);
				callBack?.Invoke(arg1: true, null);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19539);
				callBack?.Invoke(arg1: false, null);
			}
		}), 0);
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
		ShopItem = new PinballShopItem();
		return ShopItem;
	}

	public override void ShopItemRefresh()
	{
		PinballShopItem pinballShopItem = ShopItem as PinballShopItem;
		PinballExchangeShopItemProxy pinballExchangeShopItemProxy = ShopItemProxy as PinballExchangeShopItemProxy;
		if (pinballShopItem != null && pinballExchangeShopItemProxy != null)
		{
			pinballShopItem.RefreshByData(pinballExchangeShopItemProxy);
			pinballShopItem.HideItemCost();
			pinballShopItem.SetItemFrameVisible(visible: false);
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
		UpdateLeftTime();
		UpdateLockData();
	}

	public void UpdateMaxBuyCount()
	{
		if (GoodsData == null)
		{
			return;
		}
		PayShopGoodsData goodsData = GoodsData.GetGoodsData();
		if (goodsData != null)
		{
			int id = goodsData.Price.Id;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(id);
			int nowPrice = goodsData.GetNowPrice();
			int num = ((nowPrice > 0) ? (itemCountByConfigId / nowPrice) : int.MaxValue);
			int num2 = ((!goodsData.HasBuyLimit()) ? num : Math.Min(goodsData.GetRemainingCount(), num));
			if (goodsData.HasOnceBuyLimit())
			{
				num2 = Math.Min(num2, goodsData.OnceBuyLimit);
			}
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(goodsData.ItemId);
			InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(goodsData.ItemId);
			if (itemConfigData != null && itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem && Array.IndexOf(itemConfigData.ShowTypes, 30) >= 0)
			{
				num2 = 1;
			}
			if (Array.IndexOf(itemConfigData.ShowTypes, 30) >= 0)
			{
				int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(goodsData.ItemId);
				int roleLeftResonantCountWithInventoryItem = RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(resonantItemRoleId[0]);
				roleLeftResonantCountWithInventoryItem = ((roleLeftResonantCountWithInventoryItem == 0) ? 1 : roleLeftResonantCountWithInventoryItem);
				num2 = ((num2 > roleLeftResonantCountWithInventoryItem) ? roleLeftResonantCountWithInventoryItem : num2);
			}
			MaxBuyCount = num2;
		}
	}

	public void UpdateExchangeTableTextId()
	{
		ExchangeTableTextId = "";
	}
}
