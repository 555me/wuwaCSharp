using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawTipCostItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnTipCost = 0;

		public const int TexIcon = 1;

		public const int TxtValue = 2;

		public const int TexCoinIcon = 3;

		public const int TxtNum = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnTipCostClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Refresh();
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
	}

	public void Refresh()
	{
		SolarSchoolPrizeDrawingCenter instance = SolarSchoolPrizeDrawingCenter.Instance;
		SolarSchoolCostCurrency costA = instance.GetCostA();
		bool flag = instance.GetCurrencyCount(costA) <= 0;
		SolarSchoolCostCurrency currency = (flag ? instance.GetCostB() : costA);
		string path = (flag ? UiResourceConfig.Instance.GetResourcePath("T_IconSolarSchoolZS00Coin") : instance.GetCurrencyIcon(currency));
		SetTextureByPath(path, GetTexture(3));
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(instance.GetCurrencyCount(currency).ToString(), true);
		}
	}

	private void OnItemChanged(int itemId)
	{
		if (MatchesCurrency(ESolarSchoolCostSource.Item, itemId))
		{
			Refresh();
		}
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (MatchesCurrency(ESolarSchoolCostSource.Attr, (int)attr))
		{
			Refresh();
		}
	}

	private bool MatchesCurrency(ESolarSchoolCostSource source, int id)
	{
		SolarSchoolPrizeDrawingCenter instance = SolarSchoolPrizeDrawingCenter.Instance;
		SolarSchoolCostCurrency costA = instance.GetCostA();
		SolarSchoolCostCurrency costB = instance.GetCostB();
		if (costA.Source != source || costA.Id != id)
		{
			if (costB.Source == source)
			{
				return costB.Id == id;
			}
			return false;
		}
		return true;
	}

	private void OnBtnTipCostClick()
	{
	}
}
