using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsTargetGrid : GridProxyAbstract<TetrisTargetData>
{
	private static class EComponents
	{
		public const int Icon = 0;

		public const int Count = 1;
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
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(TetrisTargetData data, bool isSelected, int gridIndex)
	{
		SetSpriteByPath(data.Icon, GetSprite(0), setSize: false);
		GetText(1).SetText(data.Num.ToString(), true);
	}
}
