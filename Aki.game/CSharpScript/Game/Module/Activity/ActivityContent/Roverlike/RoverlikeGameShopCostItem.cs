using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopCostItem : UiPanelBase
{
	private class EComponents
	{
		public const int TextureCostIcon = 0;

		public const int TxtCost = 1;

		public const int TxtPlace = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IRoverlikeGameShopGridData data, int insideCurrencyItemId, int currencyCount)
	{
		bool flag = currencyCount < data.FinalPrice;
		bool flag2 = data.OriginalPrice != data.FinalPrice;
		UUIText text = GetText(1);
		if (flag2)
		{
			string textStringId = (flag ? "RoverRogue_ShopPriceWithDiscount_NE" : "RoverRogue_ShopPriceWithDiscount");
			LguiUtil.Instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.FinalPrice, data.OriginalPrice }));
		}
		else
		{
			string textStringId2 = (flag ? "RoverRogue_ShopPrice_NE" : "RoverRogue_ShopPrice");
			LguiUtil.Instance.SetLocalTextNew(text, textStringId2, new _003C_003Ez__ReadOnlySingleElementList<object>(data.FinalPrice));
		}
		((UUIItem)GetText(2)).SetUIActive(false);
		UUITexture texture = GetTexture(0);
		SetItemIcon(texture, insideCurrencyItemId);
	}
}
