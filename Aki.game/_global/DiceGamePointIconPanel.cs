using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGamePointIconPanel : GridProxyAbstract<int>
{
	private enum EComponents
	{
		PointSprite,
		BackgroundSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		string pointSpritePath = GetPointSpritePath(data);
		bool flag = !string.IsNullOrEmpty(pointSpritePath);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		if (flag)
		{
			SetSpriteByPath(pointSpritePath, GetSprite(0), setSize: false);
		}
	}

	public override void Clear()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	private string GetPointSpritePath(int point)
	{
		if (point < 1 || point > 6)
		{
			return string.Empty;
		}
		return UiResourceConfig.Instance.GetResourcePath($"SP_IconDice{point}");
	}
}
