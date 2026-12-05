using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoViewShopDiscountTag : MediumItemGridComponent
{
	private class ERogueInfoViewShopDiscountTagDefine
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

	protected override void OnRefresh(object? param = null)
	{
		if (param is RogueGainEntry rogueGainEntry)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "RogueInfoViewShopDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>(rogueGainEntry.Discounted.ToString()));
		}
	}
}
