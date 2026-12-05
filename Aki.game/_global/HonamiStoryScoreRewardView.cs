using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryScoreRewardView : UiViewBase
{
	private enum EHonamiStoryScoreRewardComponent
	{
		ItemCaption
	}

	public HonamiStoryScoreRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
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
}
