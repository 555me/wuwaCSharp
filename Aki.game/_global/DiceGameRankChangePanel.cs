using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameRankChangePanel : UiPanelBase
{
	private enum EComponents
	{
		RankNameText,
		PreviousRankText,
		CurrentRankText
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	internal void RefreshLocalName(string nameTextKey, string before, string after)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), nameTextKey);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(before, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(after, true);
		}
	}
}
