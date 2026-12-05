using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoViewShopDiscount : MediumItemGridComponent
{
	private class ERogueInfoViewShopDiscountDefine
	{
		public const int TexIcon = 0;

		public const int TxtPrice = 1;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemDiscount";
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? param = null)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (!(param is RogueGainEntry rogueGainEntry))
		{
			return;
		}
		if (rogueGainEntry.IsDiscounted())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueInfoViewShopPriceWithDiscount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { rogueGainEntry.CurrentPrice, rogueGainEntry.OriginalPrice }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueInfoViewShopPrice", new _003C_003Ez__ReadOnlySingleElementList<object>(rogueGainEntry.OriginalPrice));
		}
		if (rogueGainEntry.ShopItemCoinId != 0)
		{
			Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(rogueGainEntry.ShopItemCoinId);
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
				obj = "";
			}
			SetTextureByPath((string)obj, GetTexture(0));
		}
	}
}
