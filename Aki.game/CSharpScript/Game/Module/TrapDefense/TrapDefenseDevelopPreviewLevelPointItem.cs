using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseDevelopPreviewLevelPointItem : GridProxyAbstract<bool>
{
	private class ELevelPoint
	{
		public const int Point = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(data);
		}
	}
}
