using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridRightTopValueComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int TextContent = 0;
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
		return "UiItem_EnemyCount";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is string text))
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(text);
		SetActive(flag);
		if (flag)
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
