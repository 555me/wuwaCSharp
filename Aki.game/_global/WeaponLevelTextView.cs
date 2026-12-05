using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeaponLevelTextView : UiPanelBase
{
	private enum ELevelTextComponent
	{
		CurrentLevelText,
		MaxLevelText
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

	protected override void OnStart()
	{
		((UUIItem)GetText(0)).SetUIActive(true);
		((UUIItem)GetText(1)).SetUIActive(true);
	}

	public void SetCurrentLevelText(int level)
	{
		LguiUtil.Instance.SetLocalText(GetText(0), "WeaponLevelUpLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}

	public void SetMaxLevelText(int maxLevel)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), "WeaponMaxLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(maxLevel));
	}
}
