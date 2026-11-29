using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridLeftUpperIconComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int ElementTexture = 0;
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

	protected override string GetResourceId()
	{
		return "UiItem_ItemElement";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is string text) || string.IsNullOrEmpty(text))
		{
			SetActive(visibility: false);
			return;
		}
		UUITexture texture = GetTexture(0);
		SetTextureShowUntilLoaded(text, texture);
		SetActive(visibility: true);
	}
}
