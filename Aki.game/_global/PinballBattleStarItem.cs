using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class PinballBattleStarItem : GridProxyAbstract<bool>
{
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

	public override void Refresh(bool isBright, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isBright);
		}
	}
}
