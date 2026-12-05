using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopDiscountTagComponent : MediumItemGridComponent
{
	private class EComponents
	{
		public const int TxtDiscount = 0;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemDiscountTag";
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		if (data is IRoverlikeGameShopGridData roverlikeGameShopGridData)
		{
			bool flag = roverlikeGameShopGridData.OriginalPrice > roverlikeGameShopGridData.FinalPrice;
			if (roverlikeGameShopGridData.IsBought || !flag)
			{
				SetActive(visibility: false);
				return;
			}
			int originalPrice = roverlikeGameShopGridData.OriginalPrice;
			int num = (int)Math.Floor((double)roverlikeGameShopGridData.FinalPrice / (double)originalPrice * 100.0);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "RogueInfoViewShopDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>((100 - num).ToString()));
			SetActive(visibility: true);
		}
	}
}
