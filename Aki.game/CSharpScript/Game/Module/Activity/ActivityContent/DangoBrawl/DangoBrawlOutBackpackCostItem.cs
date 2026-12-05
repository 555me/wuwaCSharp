using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackCostItem : UiPanelBase
{
	private enum EComponents
	{
		SprCost,
		TextCost
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetCostIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false);
	}

	public void SetCostNum(int costNum)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(costNum.ToString(), true);
		}
	}
}
