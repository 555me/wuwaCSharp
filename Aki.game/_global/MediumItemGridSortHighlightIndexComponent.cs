using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridSortHighlightIndexComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int SortIndexText = 0;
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

	protected override string GetResourceId()
	{
		return "UiItem_ItemSortNumYellow";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is int num) || num == 0)
		{
			SetActive(visibility: false);
			return;
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		SetActive(visibility: true);
	}
}
