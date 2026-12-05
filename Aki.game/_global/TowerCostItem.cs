using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerCostItem : UiPanelBase
{
	private enum EChildType
	{
		NumberText,
		IconItem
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
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Update(int cost)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		text.SetText(cost.ToString(), true);
		Nullable val;
		if (cost >= 4)
		{
			val = TowerData.highColor;
		}
		else
		{
			val = ((cost == 0) ? TowerData.noneColor : TowerData.lowColor);
		}
		((UUIItem)text).SetColor(val.Value);
		GetItem(1).SetColor(val.Value);
	}
}
