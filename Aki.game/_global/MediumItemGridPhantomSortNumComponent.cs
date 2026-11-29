using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridPhantomSortNumComponent : MediumItemGridComponent
{
	private class EComponent
	{
		public const int TxtSortNum = 0;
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
		return "UiItem_ItemBSortNumA";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is int num)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(num.ToString(), true);
			}
			SetActive(num > 0);
		}
	}
}
