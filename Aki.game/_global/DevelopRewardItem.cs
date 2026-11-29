using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DevelopRewardItem : UiPanelBase
{
	private class ELevelItem
	{
		public const int Light = 0;

		public const int Dark = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void SetIsUnlock(bool bUnlock)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(bUnlock);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!bUnlock);
		}
	}
}
