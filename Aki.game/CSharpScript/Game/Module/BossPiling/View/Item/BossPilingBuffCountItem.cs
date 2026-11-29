using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBuffCountItem : UiPanelBase
{
	private enum ECount
	{
		Txt
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int count)
	{
		SetUiActive(count >= 2);
		if (count >= 2)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText($"x{count}", true);
			}
		}
	}
}
