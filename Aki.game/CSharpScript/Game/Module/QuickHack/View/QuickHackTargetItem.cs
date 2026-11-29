using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class QuickHackTargetItem : UiPanelBase
{
	private class ETargetItemComponentType
	{
		public const int TitleText = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshTitle(string title)
	{
		GetText(3).SetText(title, true);
	}
}
