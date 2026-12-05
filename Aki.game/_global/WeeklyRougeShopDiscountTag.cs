using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

public class WeeklyRougeShopDiscountTag : MediumItemGridComponent
{
	private enum EWeeklyRogueShopDiscountTagDefine
	{
		TxtDiscount
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemDiscountTag";
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnRefresh(object data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueWeeklyGoods val = (RogueWeeklyGoods)data;
		double num = (1.0 - (double)val.CurPrice / (double)val.SourcePrice) * 100.0;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "RogueInfoViewShopDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}
}
