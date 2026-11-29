using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePhantomDotItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int Item = 0;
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

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		GetItem(0).SetUIActive(isSelected);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetItem(0).SetUIActive(false);
	}

	public override void OnSelected(bool fireEvent)
	{
		GetItem(0).SetUIActive(true);
	}
}
