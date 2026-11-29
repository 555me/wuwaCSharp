using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridSpriteIconComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int SpriteIcon = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemSprite";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is string text) || string.IsNullOrEmpty(text))
		{
			SetActive(visibility: false);
			return;
		}
		UUISprite sprite = GetSprite(0);
		SetSpriteByPath(text, sprite, setSize: false);
		SetActive(visibility: true);
	}
}
