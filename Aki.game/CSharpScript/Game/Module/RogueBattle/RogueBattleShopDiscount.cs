using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleShopDiscount : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemDiscount";
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(0, typeof(UUITexture))
		};
	}

	protected override void OnRefresh(object data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		RogueResGainData val = (RogueResGainData)data;
		if (val.RogueResShopToken == null)
		{
			return;
		}
		RogueResShopToken rogueResShopToken = val.RogueResShopToken;
		if (rogueResShopToken.CurPrice != rogueResShopToken.SourcePrice)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueInfoViewShopPriceWithDiscount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { rogueResShopToken.CurPrice, rogueResShopToken.SourcePrice }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueInfoViewShopPrice", new _003C_003Ez__ReadOnlySingleElementList<object>(rogueResShopToken.SourcePrice));
		}
		if (rogueResShopToken.ItemId != 0)
		{
			Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(rogueResShopToken.ItemId);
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
			SetTextureByPath((string)obj, GetTexture(0));
		}
	}
}
