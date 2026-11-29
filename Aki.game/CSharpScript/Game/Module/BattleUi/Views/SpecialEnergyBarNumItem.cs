using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarNumItem : UiPanelBase
{
	private enum EChildType
	{
		NumText
	}

	private int Num = -1;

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

	public void SetNum(int num)
	{
		if (Num != num)
		{
			Num = num;
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(num.ToString(), true);
			}
		}
	}
}
