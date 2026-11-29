using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrActivityProgressItem : GridProxyAbstract<List<bool>>
{
	private class EComponent
	{
		public const int PanelLeft = 0;

		public const int PanelRight = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(List<bool> pointState, bool isSelected, int gridIndex)
	{
		GetItem(0).SetUIActive(pointState[0]);
		GetItem(1).SetUIActive(pointState[1]);
	}
}
