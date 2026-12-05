using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoAbyssGoalItem : GridProxyAbstract<GoalPanelData>
{
	private enum EGoalComponent
	{
		Desc,
		GoalText
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(GoalPanelData data, bool isSelected, int gridIndex)
	{
		GetText(0).SetText(data.Title, true);
		GetText(1).SetText(data.Desc ?? "", true);
	}
}
