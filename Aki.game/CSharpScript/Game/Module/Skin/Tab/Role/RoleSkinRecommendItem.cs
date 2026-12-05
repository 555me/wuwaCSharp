using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Tab.Role;

public class RoleSkinRecommendItem : UiPanelBase
{
	private enum EComponent
	{
		RewardHorizontalLayout,
		RewardItem,
		TimeText,
		SkinNameText,
		SkinSubNameText,
		NowPrice,
		BeforePrice,
		BuyButton,
		HaveItem,
		BuyItemIcon,
		TimeLimitBg,
		TimeLimitItem,
		ItemCoupon,
		TextCouponDiscount,
		TextureCouponIcon
	}

	private ShopSkinData? CurrentRoleSkinData;

	private PayShopRecommendData? RecommendData;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ItemLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickBuyButton)) };
	}

	private void OnClickBuyButton()
	{
		SkinBuyDetailViewData skinBuyDetailViewData = SkinBuyDetailViewData.Create(new List<ShopSkinData> { CurrentRoleSkinData });
		skinBuyDetailViewData.SetPreviewTitle("RoleSkinPreviewTitle_Text");
		skinBuyDetailViewData.SetIndex(0);
		UiManager.Instance.OpenView(EUiViewName.SkinBuyDetailView, skinBuyDetailViewData);
		OnClickRecommendSkinButtonLogEvent onClickRecommendSkinButtonLogEvent = new OnClickRecommendSkinButtonLogEvent();
		onClickRecommendSkinButtonLogEvent.i_operation_type = 1;
		LogReportController.Instance.LogReport(onClickRecommendSkinButtonLogEvent);
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(0), InitGridItem);
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid
		{
			OnClickRecommendSkinButtonCallback = (int itemId) =>
			{
				OnClickRecommendSkinButtonLogEvent logData = new OnClickRecommendSkinButtonLogEvent
				{
					i_operation_type = 0,
					i_item_id = itemId
				};
				LogReportController.Instance.LogReport(logData);
			}
		};
	}

	public void Refresh(int recommendId)
	{
		RecommendData = PayShopModel.Instance.GetRecommendDataById(recommendId);
		PayShopGoods payShopGoods = PayShopModel.Instance.GetPayShopGoods(RecommendData.RecommendId);
		if (payShopGoods != null)
		{
			CurrentRoleSkinData = ShopSkinData.Create(payShopGoods);
		}
		else
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)28, "PayShopData is null", new ReadOnlySpan<(string, object)>(("id", (object)recommendId)));
		}
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshTimeText(CurrentRoleSkinData);
		RefreshSkinName(CurrentRoleSkinData);
		RefreshSubName(CurrentRoleSkinData);
		RefreshBuyItemIcon(CurrentRoleSkinData);
		RefreshSourcePriceText(CurrentRoleSkinData);
		RefreshNowPriceText(CurrentRoleSkinData);
		RefreshBuyButtonState(CurrentRoleSkinData);
		RefreshHaveItem(CurrentRoleSkinData);
		RefreshLayout(CurrentRoleSkinData);
		RefreshCouponDiscount(CurrentRoleSkinData);
	}

	private void RefreshTimeText(ShopSkinData? data)
	{
		if (data == null)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText("", true);
			}
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		object discountTimeData = data.GetDiscountTimeData();
		if (discountTimeData == null)
		{
			((UUIItem)GetText(2)).SetUIActive(false);
			UUIItem? item3 = GetItem(10);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(11);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			return;
		}
		((UUIItem)GetText(2)).SetUIActive(true);
		UUIItem? item5 = GetItem(10);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		UUIItem? item6 = GetItem(11);
		if (item6 != null)
		{
			item6.SetUIActive(true);
		}
		UUIText text2 = GetText(2);
		if (discountTimeData is PayShowCountDownRemainTime<string>)
		{
			text2.SetText(((PayShowCountDownRemainTime<string>)discountTimeData).Value, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text2, ((PayShowCountDownRemainTime<IRemainTime>)discountTimeData).Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(((PayShowCountDownRemainTime<IRemainTime>)discountTimeData).Value.TimeValue));
		}
	}

	private void RefreshSkinName(ShopSkinData? data)
	{
		if (data == null)
		{
			GetText(3).SetText("", true);
			return;
		}
		string titleName = data.GetRoleSkinData().GetTitleName();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), titleName);
	}

	private void RefreshSubName(ShopSkinData? data)
	{
		if (data == null)
		{
			GetText(4).SetText("", true);
			return;
		}
		string subTitle = data.GetRoleSkinData().GetSubTitle();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), subTitle);
	}

	private void RefreshBuyItemIcon(ShopSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(9)).SetUIActive(false);
			return;
		}
		bool ifDirect = data.GetIfDirect();
		((UUIItem)GetTexture(9)).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = data.GetPriceData();
			SetItemIcon(GetTexture(9), priceData.CurrencyId);
		}
	}

	private void RefreshSourcePriceText(ShopSkinData? data)
	{
		if (data == null)
		{
			GetText(6).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			GetText(6).SetText("", true);
			return;
		}
		int? originalPrice = data.GetPriceData().OriginalPrice;
		if (!originalPrice.HasValue)
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(6)).SetUIActive(true);
		GetText(6).SetText("<s>" + originalPrice.Value + "</s>", true);
	}

	private void RefreshNowPriceText(ShopSkinData? data)
	{
		if (data == null)
		{
			GetText(5).SetText("", true);
		}
		else if (data.GetIfDirect())
		{
			string directPriceText = data.GetDirectPriceText();
			GetText(5).SetText(directPriceText, true);
		}
		else
		{
			int nowPrice = data.GetPriceData().NowPrice;
			GetText(5).SetText(nowPrice.ToString(), true);
		}
	}

	private void RefreshBuyButtonState(ShopSkinData? data)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetIfCanBuy();
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(ifCanBuy);
	}

	private void RefreshHaveItem(ShopSkinData? data)
	{
		if (data == null)
		{
			GetItem(8).SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(8).SetUIActive(!ifCanBuy);
	}

	private void RefreshLayout(ShopSkinData? data)
	{
		if (data == null)
		{
			ItemLayout?.SetActive(bActive: false);
			return;
		}
		TItem[] allReward = data.GetAllReward();
		List<SkinRewardData> list = new List<SkinRewardData>();
		TItem[] array = allReward;
		for (int i = 0; i < array.Length; i++)
		{
			TItem tItem = array[i];
			SkinRewardData skinRewardData = new SkinRewardData();
			TItem value = new TItem(new InventoryDefine.GetItemData(tItem.ItemData.ItemId, tItem.ItemData.IncId), tItem.Count);
			skinRewardData.ItemData = value;
			skinRewardData.FinishState = data.GetCurrentGoodsData().IsSoldOut();
			list.Add(skinRewardData);
		}
		ItemLayout?.SetActive(list.Count != 0);
		ItemLayout?.RefreshByData(list);
	}

	private void RefreshCouponDiscount(ShopSkinData? data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			GetItem(12).SetUIActive(false);
			return;
		}
		CommonItemData availableCouponItem = data.GetCurrentGoodsData().GetAvailableCouponItem();
		if (availableCouponItem == null)
		{
			GetItem(12).SetUIActive(false);
			return;
		}
		GetItem(12).SetUIActive(true);
		int availableCouponDiscount = data.GetCurrentGoodsData().GetAvailableCouponDiscount();
		GetText(13).SetText((-availableCouponDiscount).ToString(), true);
		UUITexture texture = GetTexture(14);
		ItemInfo value = availableCouponItem.GetConfig().As<ItemInfo>().Value;
		SetTextureByPath(value.IconSmall, texture);
	}
}
