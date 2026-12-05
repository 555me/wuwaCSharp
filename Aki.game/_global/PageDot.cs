using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PageDot<TData> : GridProxyAbstract<TData>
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

	protected override void OnStart()
	{
		UpdateShow(show: false);
	}

	public override void Refresh(TData data, bool isSelected, int gridIndex)
	{
	}

	public void UpdateShow(bool show)
	{
		GetItem(0).SetUIActive(show);
	}
}
