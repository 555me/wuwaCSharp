using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleDiscountTagComponent : MediumItemGridComponent
{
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
		RogueResGainData val = (RogueResGainData)data;
		if (val.RogueResShopToken != null)
		{
			int sourcePrice = val.RogueResShopToken.SourcePrice;
			int num = (int)Math.Floor((double)val.RogueResShopToken.CurPrice / (double)sourcePrice * 100.0);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "RogueInfoViewShopDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>((100 - num).ToString()));
		}
	}
}
