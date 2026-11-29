using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainCluePagePoint : GridProxyAbstract<bool>
{
	private static class EPagePoint
	{
		public const int SpriteBg = 0;

		public const int SpriteSelect = 1;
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

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(1)).SetUIActive(data);
		((UUIItem)GetSprite(0)).SetUIActive(!data);
	}
}
