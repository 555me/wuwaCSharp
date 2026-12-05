using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;

public class PinballItemGridRoleNumberComponent : PinballItemGridComponentBase
{
	private enum EComponent
	{
		NumberSprite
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

	protected override string? OnGetResourceId()
	{
		return "UiItem_ItemBaseNum";
	}

	protected override void OnRefresh(params object[] args)
	{
		int num = (int)args[0];
		if (num <= 0)
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ComItemNum0" + num);
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
	}
}
