using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridItemPriceComponent : MediumItemGridComponent
{
	private class EComponents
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
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is IMediumItemPrice mediumItemPrice))
		{
			SetActive(visibility: false);
			return;
		}
		SetPrice(mediumItemPrice.CurPrice, mediumItemPrice.OriginalPrice, mediumItemPrice.CurrencyNotEnough);
		SetTexture(mediumItemPrice.TexPath);
		SetActive(visibility: true);
	}

	public void SetPrice(int curPrice, int? originalPrice, bool? notEnough = null)
	{
		if (originalPrice.HasValue && curPrice != originalPrice)
		{
			string textStringId = ((notEnough == true) ? "RogueInfoViewShopPriceWithDiscount_NE" : "RogueInfoViewShopPriceWithDiscount");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curPrice, originalPrice }));
		}
		else
		{
			string textStringId2 = ((notEnough == true) ? "RogueInfoViewShopPrice_NE" : "RogueInfoViewShopPrice");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId2, new _003C_003Ez__ReadOnlySingleElementList<object>(curPrice));
		}
	}

	public void SetTexture(string? path)
	{
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		if (!string.IsNullOrEmpty(path))
		{
			SetTextureShowUntilLoaded(path, texture);
		}
	}
}
