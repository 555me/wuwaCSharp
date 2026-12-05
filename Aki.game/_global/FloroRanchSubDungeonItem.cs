using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchSubDungeonItem : GridProxyAbstract<FloroRanchSubDungeonData>
{
	private class EComponents
	{
		public const int SpriteFinished = 0;

		public const int SpriteLock = 1;

		public const int SpriteFinishedLine = 2;

		public const int SpriteOriginalLine = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(FloroRanchSubDungeonData data, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(gridIndex != 0);
		}
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.IsFinished);
		}
		UUISprite? sprite3 = GetSprite(2);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(data.IsFinished && gridIndex != 0);
		}
		UUISprite? sprite4 = GetSprite(1);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(!data.IsUnLock);
		}
	}
}
