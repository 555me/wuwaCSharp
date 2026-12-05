using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeeklyRogueShopDetail : UiPanelBase
{
	private enum EWeeklyRogueShopDetailDefine
	{
		TxtName,
		TxtHave,
		TxtType,
		TxtDesc,
		PanelAttr,
		AttrItem,
		PanelCost,
		BtnConfirm,
		TextureCurrencyIcon,
		TxtCurrencyCurPrice,
		TxtCurrencyOriginPrice,
		ElementLayout,
		TagLayout,
		TagItem
	}

	private GenericLayout<WeeklyRogueTagItem, int>? TagLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIHorizontalLayout)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnBtnConfirm)) };
	}

	protected override void OnStart()
	{
		TagLayout = new GenericLayout<WeeklyRogueTagItem, int>((UUILayoutBase)(object)GetHorizontalLayout(12), OnCreateTagItem);
	}

	public void Refresh(RogueWeeklyEntry data)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected I4, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(data.ConfigId);
		if (!rogueWeeklyBuffPool.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
		instance.SetLocalTextNew(text, value.BuffName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = rogueWeeklyBuffPool.Value;
		string buffDesc = value.BuffDesc;
		value = rogueWeeklyBuffPool.Value;
		instance2.SetLocalTextNew(text2, buffDesc, value.BuffDescParam());
		LguiUtil.Instance.SetLocalTextNew(GetText(2), $"WeeklyRoguelikeShopItemType{(int)data.Type}");
		RogueWeeklyGoods rogueWeeklyGoods = data.RogueWeeklyGoods;
		bool flag = rogueWeeklyGoods.CurPrice != rogueWeeklyGoods.SourcePrice;
		int num = (flag ? rogueWeeklyGoods.CurPrice : rogueWeeklyGoods.SourcePrice);
		Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(80100000);
		int currency = WeeklyRogueModel.Instance.GetCurrency(80100000);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "RogueShopOriginPriceDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>(rogueWeeklyGoods.SourcePrice.ToString()));
		}
		else
		{
			UUIText text3 = GetText(10);
			if (text3 != null)
			{
				text3.SetText("", true);
			}
		}
		UUIText text4 = GetText(9);
		if (text4 != null)
		{
			text4.SetText(num.ToString(), true);
			((UUIItem)text4).useChangeColor = currency < num;
		}
		object obj;
		if (!rogueCurrencyConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RogueCurrency valueOrDefault = rogueCurrencyConfig.GetValueOrDefault();
			obj = valueOrDefault.IconSmall;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		SetTextureByPath((string)obj, GetTexture(8));
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!rogueWeeklyGoods.IsSell);
		}
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
		UUIButtonComponent? button2 = GetButton(7);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!rogueWeeklyGoods.IsSell);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(11);
		if (horizontalLayout != null)
		{
			((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().SetUIActive(false);
		}
		List<int> rogueWeeklyBuffTagIdList = WeeklyRogueModel.Instance.GetRogueWeeklyBuffTagIdList(data.ConfigId);
		TagLayout.SetActive(rogueWeeklyBuffTagIdList.Count > 0);
		if (rogueWeeklyBuffTagIdList.Count > 0)
		{
			TagLayout.RefreshByData(rogueWeeklyBuffTagIdList);
		}
	}

	private void OnBtnConfirm()
	{
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		WeeklyRogueController.Instance.SelectOptionRequest((bool success) =>
		{
			UUIButtonComponent? button2 = GetButton(7);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(true);
			}
			if (success)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WeRogueStorePurchaseSuccessText");
			}
		});
	}

	private WeeklyRogueTagItem OnCreateTagItem()
	{
		return new WeeklyRogueTagItem();
	}
}
