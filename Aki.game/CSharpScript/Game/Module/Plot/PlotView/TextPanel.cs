using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

internal class TextPanel : UiPanelBase
{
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

	public void SetText(string text)
	{
		UUIText text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		FloatingSubtitleLanguageUtil.Instance.ApplySpaceMark(text2);
	}
}
