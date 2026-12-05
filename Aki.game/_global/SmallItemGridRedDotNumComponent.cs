using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridRedDotNumComponent : SmallItemGridComponent
{
	private enum EChildType
	{
		TxtContent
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

	protected override void OnRefresh(object? tempData)
	{
		if (!(tempData is int num) || num <= 0)
		{
			SetActive(visibility: false);
			return;
		}
		GetText(0).SetText(num.ToString(), true);
		SetActive(visibility: true);
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRedDotNum";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Top;
	}
}
