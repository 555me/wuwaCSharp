using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PayShop.MotorSkinTab;

internal class SkinItemContent : GridProxyAbstract<SkinItemContentData>
{
	private enum EShopMotorItemComponents
	{
		BtnClick,
		TexQualityBgA,
		TexIconType,
		TexIcon,
		TexQualityBgB,
		SpriteModelCol01,
		SpriteModelCol02,
		TxtName,
		PanelRewardList,
		BtnReward01,
		TexQualityBar,
		TxtPrice,
		PanelDiscountTime,
		TxtTime,
		TxtLimit,
		PanelGot,
		PanelRedDot,
		PanelTag
	}

	private GenericLayout<RewardItemGrid, IRewardItemGridData>? RewardLayout;

	private SkinItemContentData? CurrentShopMotorSkinData;

	private TotalTopUpPayAdditiveTagItem? TotalTopUpTagItem;

	private int CurrentIndex;

	private int? CacheTotalTopUpData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIText)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIText)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBuyButton)) };
	}

	protected override void OnStart()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		RewardLayout = new GenericLayout<RewardItemGrid, IRewardItemGridData>((UUILayoutBase)(object)GetHorizontalLayout(8), OnCreateRewardItem);
		TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
		UniTaskExtensions.ContinueWith(TotalTopUpTagItem.CreateByResourceIdAsync("UiItem_CumulativeRechargeScoreTag", GetItem(17)), (Action)(() =>
		{
			if (CacheTotalTopUpData.HasValue)
			{
				TotalTopUpTagItem?.RefreshByGoodsId(CacheTotalTopUpData.Value);
			}
		}));
	}

	private RewardItemGrid OnCreateRewardItem()
	{
		return new RewardItemGrid();
	}

	private void OnClickBuyButton()
	{
		if (CurrentShopMotorSkinData != null)
		{
			List<ShopMotorSkinData> list = new List<ShopMotorSkinData>();
			int count = CurrentShopMotorSkinData.AllData.Count;
			for (int i = 0; i < count; i++)
			{
				ShopMotorSkinData item = ShopMotorSkinData.Create(CurrentShopMotorSkinData.AllData[i]);
				list.Add(item);
			}
			MotorSkinBuyDetailViewData motorSkinBuyDetailViewData = MotorSkinBuyDetailViewData.Create(list);
			motorSkinBuyDetailViewData.SetIndex(CurrentIndex);
			motorSkinBuyDetailViewData.SetPreviewTitle("MotorSkinShopTitle_Text");
			UiManager.Instance.OpenView(EUiViewName.MotorSkinBuyDetailView, motorSkinBuyDetailViewData);
			PayShopGoods currentGoodsData = list[CurrentIndex].GetCurrentGoodsData();
			PayShopController.Instance.SendSkinTabGiftClickLogData(currentGoodsData.GetGoodsId(), (int)currentGoodsData.PayShopId, currentGoodsData.GetGoodsData().TabId, currentGoodsData.IfPayGift());
		}
	}

	public override void Refresh(SkinItemContentData data, bool isSelected, int gridIndex)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		ShopMotorSkinData shopMotorSkinData = data.ShopMotorSkinData;
		CurrentShopMotorSkinData = data;
		CurrentIndex = gridIndex;
		if (shopMotorSkinData == null)
		{
			return;
		}
		Nullable val = shopMotorSkinData.GetMotorSkinData()?.GetMotorSkinShow();
		if (!val.HasValue)
		{
			return;
		}
		RefreshName(val.Value);
		RefreshIcon(val.Value);
		RefreshQuality(val.Value);
		RefreshPrice(shopMotorSkinData);
		RefreshTime(shopMotorSkinData);
		RefreshLimit(shopMotorSkinData);
		RefreshGotState(shopMotorSkinData);
		RefreshRedDotState(shopMotorSkinData);
		CacheTotalTopUpData = shopMotorSkinData.GetPayShopGoods()?.GetGoodsId() ?? 0;
		if (TotalTopUpTagItem != null && !TotalTopUpTagItem.InAsyncLoading())
		{
			TotalTopUpTagItem.RefreshByGoodsId(CacheTotalTopUpData.Value);
		}
		List<IRewardItemGridData> list = new List<IRewardItemGridData>();
		MotorSkinShow value = val.Value;
		foreach (KeyValuePair<string, int> item in value.ItemCount())
		{
			list.Add(new RewardItemGridData
			{
				IconPath = item.Key,
				Count = item.Value
			});
		}
		RewardLayout?.RefreshByData(list);
	}

	private void RefreshName(MotorSkinShow config)
	{
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.ShowTextNew(config.Name);
		}
	}

	private void RefreshIcon(MotorSkinShow config)
	{
		SetTextureByPath(config.Icon, GetTexture(3));
	}

	private void RefreshQuality(MotorSkinShow config)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int qualityId = config.QualityId;
		MotorGiftQuality value = SkinConfig.Instance.GetMotorSkinGiftQualityConfig(qualityId).Value;
		SetTextureByPath(value.BgA, GetTexture(1));
		SetTextureByPath(value.BgBar, GetTexture(10));
		SetTextureByPath(value.BgType, GetTexture(2));
		SetTextureByPath(value.BgC, GetTexture(4));
		UUISprite? sprite = GetSprite(5);
		bool flag = qualityId != 1;
		Nullable val = null;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		UUISprite? sprite2 = GetSprite(6);
		bool flag2 = qualityId != 1;
		val = null;
		((UUIItem)sprite2).SetChangeColor(flag2, ref val);
	}

	private void RefreshPrice(ShopMotorSkinData data)
	{
		IPriceData priceData = data.GetPriceData();
		if (data.GetCurrentGoodsData().IsDirect())
		{
			UUIText? text = GetText(11);
			if (text != null)
			{
				text.SetText(data.GetDirectPriceText(), true);
			}
		}
		else if (priceData != null)
		{
			UUIText? text2 = GetText(11);
			if (text2 != null)
			{
				text2.SetText(priceData.NowPrice.ToString(), true);
			}
		}
	}

	private void RefreshTime(ShopMotorSkinData data)
	{
		if (data == null)
		{
			GetItem(13).SetUIActive(false);
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = data.GetCurrentGoodsData().GetCountDownData();
		IPayShowCountDownRemainTime item = countDownData.Item2;
		if (countDownData.Item3 == 0.0)
		{
			GetItem(12).SetUIActive(false);
			return;
		}
		GetItem(12).SetUIActive(true);
		UUIText text = GetText(13);
		if (item is PayShowCountDownRemainTime<string> val)
		{
			text.SetText(val.Value, true);
		}
		else if (item is PayShowCountDownRemainTime<IRemainTime> val2)
		{
			LguiUtil.Instance.SetLocalText(text, val2.Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.Value.TimeValue));
		}
	}

	private void RefreshLimit(ShopMotorSkinData data)
	{
		UUIText text = GetText(14);
		if (data.GetIfCanBuy())
		{
			string shopTipsText = data.GetCurrentGoodsData().GetShopTipsText();
			if (text != null)
			{
				text.SetText(shopTipsText, true);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshGotState(ShopMotorSkinData data)
	{
		bool uIActive = !data.GetIfCanBuy();
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshRedDotState(ShopMotorSkinData data)
	{
		bool ifNeedRemind = data.GetCurrentGoodsData().GetIfNeedRemind();
		GetItem(16).SetUIActive(ifNeedRemind);
	}
}
