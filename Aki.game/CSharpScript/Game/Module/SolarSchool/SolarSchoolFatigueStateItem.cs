using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFatigueStateItem : UiPanelBase
{
	private class EComponents
	{
		public const int PnlStateA = 0;

		public const int PnlStateB = 1;

		public const int PnlStateC = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void SetStage(ESolarSchoolFatigueStage stage)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(stage == ESolarSchoolFatigueStage.Healthy);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(stage == ESolarSchoolFatigueStage.Tired);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(stage == ESolarSchoolFatigueStage.Sick);
		}
	}
}
