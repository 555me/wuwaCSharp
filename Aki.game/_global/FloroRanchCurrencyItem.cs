using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchCurrencyItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Texture = 0;

		public const int TextureTransition = 1;

		public const int CountText = 2;

		public const int Button = 3;
	}

	private FloroRanchCurrencyData CurrencyData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITextureTransitionComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void SetCurrencyData(FloroRanchCurrencyData currencyData)
	{
		CurrencyData = currencyData;
		UUITexture texture = GetTexture(0);
		SetTextureByPath(CurrencyData.GetIconPath(), texture, null, (bool _) =>
		{
			SetTextureAllTransition();
		});
		long amount = CurrencyData.GetAmount();
		GetText(2).SetText(FloroRanchModel.Instance.GetCoinText(amount), true);
	}

	private void SetTextureAllTransition()
	{
		UUITextureTransitionComponent uiTextureTransitionComponent = GetUiTextureTransitionComponent(1);
		if (uiTextureTransitionComponent != null)
		{
			uiTextureTransitionComponent.SetAllStateTexture(((UUITextureBase)GetTexture(0)).GetTexture());
		}
	}

	private void OnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchCommonTipsView, new FloroRanchCommonTipParam
		{
			TipType = EFloroRanchCommonTipType.Currency,
			CurrencyData = CurrencyData,
			RemoveCallback = null,
			EntityData = null,
			ToyData = null,
			CardData = null
		});
	}
}
