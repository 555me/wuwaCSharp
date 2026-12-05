using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridSubIconComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int TextureIcon = 0;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemAIcon";
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		if (data is string text)
		{
			bool flag = !string.IsNullOrEmpty(text);
			SetActive(flag);
			if (flag)
			{
				SetTextureShowUntilLoaded(text, GetTexture(0));
			}
		}
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.UnderText;
	}
}
