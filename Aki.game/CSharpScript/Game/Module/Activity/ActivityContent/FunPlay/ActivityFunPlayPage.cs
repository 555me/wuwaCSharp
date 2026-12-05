using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

internal class ActivityFunPlayPage : GridProxyAbstract<FunPlaySharpComment>
{
	private class EComponent
	{
		public const int DotPic = 0;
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

	public override void Refresh(FunPlaySharpComment data, bool isSelected, int gridIndex)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}
}
