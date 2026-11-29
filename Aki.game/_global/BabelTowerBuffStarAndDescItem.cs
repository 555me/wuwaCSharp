using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerBuffStarAndDescItem : UiPanelBase
{
	private class EComponents
	{
		public const int StarNumText = 0;

		public const int DescText = 1;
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

	public void Refresh(string starText, bool showStar, string descTextId)
	{
		((UUIItem)GetText(0)).SetUIActive(showStar);
		if (showStar)
		{
			GetText(0).SetText(starText, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), descTextId);
	}
}
