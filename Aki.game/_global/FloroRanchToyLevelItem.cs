using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchToyLevelItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ArrowItem = 0;

		public const int UpItem = 1;

		public const int UpText = 2;

		public const int LevelText = 3;
	}

	public int Level;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
	}

	public void Refresh(int level)
	{
		if (Level != level)
		{
			Level = level;
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "Farm_ToyLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(Level));
		}
	}
}
