using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class ZitherKeyGroupView : UiPanelBase
{
	private enum EZitherKeyGroupViewComponent
	{
		NoteLayout,
		DisableMask
	}

	public List<MusicalInstrumentKeyItem>? KeyItems;

	private bool IsInteractive = true;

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

	public void Refresh(bool isInteractive)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isInteractive);
		}
		if (isInteractive == IsInteractive)
		{
			return;
		}
		GetRootItem().PlayUIItemAlphaTween(IsInteractive ? 1f : 0.5f, isInteractive ? 1f : 0.5f, 0.2f);
		foreach (GuqinKeyItem keyItem in KeyItems)
		{
			keyItem.SetInteractive(isInteractive);
		}
		IsInteractive = isInteractive;
	}
}
