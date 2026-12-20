using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkinItemContent : GridProxyAbstract<MechaSkinItemContentData>
{
	private enum EComponent
	{
		BuyButton,
		TexMecha,
		TexTagIcon,
		TxtName,
		TxtPriceNow,
		TxtPricePre,
		PnlTime,
		TxtLTime,
		PnlLimited,
		TxtLimitedNum,
		PnlHave,
		PnlRewardList,
		PnlRewardLayout,
		PnlRewardItem,
		PnlNew,
		SprDiscountLabel,
		TxtDiscount,
		TexQuailty
	}

	private GenericLayout<MechaRewardItemGrid, IMechaRewardItemGridData>? RewardLayout;

	private MechaSkinItemContentData? CurrentShopMechaSkinData;

	private int CurrentIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUISprite)),
			(16, typeof(UUIText)),
			(17, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBuyButton)) };
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<MechaRewardItemGrid, IMechaRewardItemGridData>((UUILayoutBase)(object)GetHorizontalLayout(12), OnCreateRewardItem);
	}

	private MechaRewardItemGrid OnCreateRewardItem()
	{
		return new MechaRewardItemGrid();
	}

	private void OnClickBuyButton()
	{
		if (CurrentShopMechaSkinData != null)
		{
			List<ShopMechaSkinData> list = new List<ShopMechaSkinData>();
			int count = CurrentShopMechaSkinData.AllData.Count;
			for (int i = 0; i < count; i++)
			{
				ShopMechaSkinData item = ShopMechaSkinData.Create(CurrentShopMechaSkinData.AllData[i]);
				list.Add(item);
			}
			MechaSkinBuyDetailViewData mechaSkinBuyDetailViewData = MechaSkinBuyDetailViewData.Create(list);
			mechaSkinBuyDetailViewData.SetIndex(CurrentIndex);
			mechaSkinBuyDetailViewData.SetPreviewTitle("MechaSkinShopTitle_Text");
			UiManager.Instance.OpenView(EUiViewName.MechaSkinBuyDetailView, mechaSkinBuyDetailViewData);
			PayShopGoods currentGoodsData = list[CurrentIndex].GetCurrentGoodsData();
			PayShopController.Instance.SendSkinTabGiftClickLogData(currentGoodsData.GetGoodsId(), (int)currentGoodsData.PayShopId, currentGoodsData.GetGoodsData().TabId, currentGoodsData.IfPayGift());
		}
	}

	public override void Refresh(MechaSkinItemContentData data, bool isSelected, int gridIndex)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		ShopMechaSkinData shopMechaSkinData = data.ShopMechaSkinData;
		CurrentShopMechaSkinData = data;
		CurrentIndex = gridIndex;
		if (shopMechaSkinData == null)
		{
			return;
		}
		Nullable val = shopMechaSkinData.GetMechaSkinData()?.GetMechaSkinShow();
		if (!val.HasValue)
		{
			return;
		}
		RefreshRoleTexture(shopMechaSkinData);
		RefreshTagIcon(shopMechaSkinData);
		RefreshName(shopMechaSkinData);
		RefreshPrice(shopMechaSkinData);
		RefreshTime(shopMechaSkinData);
		RefreshLimit(shopMechaSkinData);
		RefreshGotState(shopMechaSkinData);
		RefreshRedDotState(shopMechaSkinData);
		RefreshDiscountLabel(shopMechaSkinData);
		RefreshTexQuailty(shopMechaSkinData);
		List<IMechaRewardItemGridData> list = new List<IMechaRewardItemGridData>();
		MechaSkinShow value = val.Value;
		foreach (KeyValuePair<string, int> item in value.ItemCount())
		{
			list.Add(new MechaRewardItemGridData
			{
				IconPath = item.Key,
				Count = item.Value
			});
		}
		RewardLayout?.RefreshByData(list);
	}

	private void RefreshRoleTexture(ShopMechaSkinData data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
			return;
		}
		string previewTextureInPayShopTab = data.GetPreviewTextureInPayShopTab();
		SetTextureByPath(previewTextureInPayShopTab, GetTexture(1));
	}

	private void RefreshTagIcon(ShopMechaSkinData data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(2)).SetUIActive(false);
			return;
		}
		string previewTextureInPayShopIcon = data.GetPreviewTextureInPayShopIcon();
		SetTextureByPath(previewTextureInPayShopIcon, GetTexture(2));
	}

	private void RefreshName(ShopMechaSkinData data)
	{
		string name = data.GetPayShopGoods().GetItemData().Name;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), name);
	}

	private void RefreshRedDotState(ShopMechaSkinData data)
	{
		bool ifNeedRemind = data.GetCurrentGoodsData().GetIfNeedRemind();
		GetItem(14).SetUIActive(ifNeedRemind);
	}

	private void RefreshPrice(ShopMechaSkinData data)
	{
		if (data.GetIfDirect())
		{
			GetText(4).SetText(data.GetDirectPriceText(), true);
		}
		else
		{
			IPriceData priceData = data.GetPriceData();
			if (priceData != null)
			{
				GetText(4).SetText(priceData.NowPrice.ToString(), true);
			}
		}
		string originalPriceText = data.GetOriginalPriceText();
		bool flag = !string.IsNullOrWhiteSpace(originalPriceText);
		UUIText? text = GetText(5);
		((UUIItem)text).SetUIActive(flag);
		text.SetText(flag ? ("<s>" + originalPriceText + "</s>") : "", true);
	}

	private void RefreshTime(ShopMechaSkinData data)
	{
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = data.GetCurrentGoodsData().GetCountDownData();
		IPayShowCountDownRemainTime item = countDownData.Item2;
		if (countDownData.Item3 == 0.0)
		{
			GetItem(6).SetUIActive(false);
			return;
		}
		GetItem(6).SetUIActive(true);
		UUIText text = GetText(7);
		if (item is PayShowCountDownRemainTime<string> val)
		{
			text.SetText(val.Value, true);
		}
		else if (item is PayShowCountDownRemainTime<IRemainTime> val2)
		{
			LguiUtil.Instance.SetLocalText(text, val2.Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.Value.TimeValue));
		}
	}

	private void RefreshLimit(ShopMechaSkinData data)
	{
		UUIText text = GetText(9);
		if (data.GetIfCanBuy())
		{
			string shopTipsText = data.GetCurrentGoodsData().GetShopTipsText();
			if (text != null)
			{
				text.SetText(shopTipsText, true);
			}
			GetItem(8).SetUIActive(true);
		}
		else
		{
			GetItem(8).SetUIActive(false);
		}
	}

	private void RefreshGotState(ShopMechaSkinData data)
	{
		bool uIActive = !data.GetIfCanBuy();
		GetItem(10).SetUIActive(uIActive);
	}

	private void RefreshDiscountLabel(ShopMechaSkinData data)
	{
		string discountText = data.GetDiscountText();
		((UUIItem)GetSprite(15)).SetUIActive(discountText != "");
		LguiUtil.Instance.SetLocalTextNew(GetText(16), discountText);
	}

	private void RefreshTexQuailty(ShopMechaSkinData data)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(17)).SetUIActive(true);
		int giftType = data.GetGiftType();
		Nullable mechaSkinGiftQualityConfig = SkinConfig.Instance.GetMechaSkinGiftQualityConfig(giftType);
		object obj;
		if (!mechaSkinGiftQualityConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaGiftQuality valueOrDefault = mechaSkinGiftQualityConfig.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		string path = (string)obj;
		SetTextureByPath(path, GetTexture(17));
	}
}
