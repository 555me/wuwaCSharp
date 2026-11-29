using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SignItem : UiPanelBase
{
	private class ESignItem
	{
		public const int Button = 0;

		public const int NormalItem1 = 1;

		public const int NormalItem2 = 2;

		public const int NormalItem3 = 3;

		public const int GoldenItem1 = 4;

		public const int GoldenItem2 = 5;

		public const int GoldenItem3 = 6;

		public const int GoldenItem4 = 7;

		public const int ItemTexture = 8;

		public const int ItemText = 9;

		public const int RedDotItem = 10;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void RefreshSignItem(bool isHyper, bool haveRedDot)
	{
		GetItem(1).SetUIActive(!isHyper);
		GetItem(2).SetUIActive(!isHyper);
		GetItem(3).SetUIActive(!isHyper);
		GetItem(4).SetUIActive(isHyper);
		GetItem(5).SetUIActive(isHyper);
		GetItem(6).SetUIActive(isHyper);
		GetItem(7).SetUIActive(isHyper & haveRedDot);
	}
}
