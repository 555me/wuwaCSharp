using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleShopDetail : UiPanelBase
{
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
			(11, typeof(UUIHorizontalLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnBtnConfirm)) };
	}

	public void Refresh(RogueResGainData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueResBuffPoolById = RogueBattleConfig.Instance.GetRogueResBuffPoolById(data.RogueResShopToken.ConfigId);
		if (!rogueResBuffPoolById.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		RogueResBuffPool value = rogueResBuffPoolById.Value;
		instance.SetLocalTextNew(text, value.BuffName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = rogueResBuffPoolById.Value;
		string buffDesc = value.BuffDesc;
		value = rogueResBuffPoolById.Value;
		instance2.SetLocalTextNew(text2, buffDesc, value.BuffDescParam());
		RogueResShopToken rogueResShopToken = data.RogueResShopToken;
		bool flag = rogueResShopToken.CurPrice != rogueResShopToken.SourcePrice;
		int num = (flag ? rogueResShopToken.CurPrice : rogueResShopToken.SourcePrice);
		Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(80100000);
		int roguelikeCurrency = RoguelikeModel.Instance.GetRoguelikeCurrency(80100000);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "RogueShopOriginPriceDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>(rogueResShopToken.SourcePrice.ToString()));
		}
		else
		{
			UUIText? text3 = GetText(10);
			if (text3 != null)
			{
				text3.SetText(string.Empty, true);
			}
		}
		UUIText? text4 = GetText(9);
		if (text4 != null)
		{
			text4.SetText(num.ToString(), true);
		}
		((UUIItem)GetText(9)).useChangeColor = roguelikeCurrency < num;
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
			item.SetUIActive(!rogueResShopToken.IsSell);
		}
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
		UUIButtonComponent? button2 = GetButton(7);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!rogueResShopToken.IsSell);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(11);
		if (horizontalLayout != null)
		{
			((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void OnBtnConfirm()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		RogueResGainData selectGainData = RogueBattleModel.Instance.SelectGainData;
		if (selectGainData != null)
		{
			UniTaskExtensions.Forget(RogueBattleController.Instance.SelectTokenRequest(selectGainData.RogueResShopToken.Index));
		}
	}
}
