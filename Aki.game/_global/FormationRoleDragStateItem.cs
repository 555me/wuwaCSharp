using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FormationRoleDragStateItem : UiPanelBase
{
	private enum EChildType
	{
		CanChangeItem = 2,
		BarItem,
		BarSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public float GetCanChangeAlpha()
	{
		return GetItem(2).GetAlpha();
	}

	public void SetBarFill(float value)
	{
		GetItem(3).SetUIActive(value > 0f);
		GetSprite(4).SetFillAmount(value);
	}
}
