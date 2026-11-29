using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerSettlementRoundPanel : UiPanelBase
{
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

	public void RefreshRoundScore(int roundScore)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(roundScore.ToString(), true);
		}
	}

	public void RefreshRoundTitle(string title)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), title);
	}
}
