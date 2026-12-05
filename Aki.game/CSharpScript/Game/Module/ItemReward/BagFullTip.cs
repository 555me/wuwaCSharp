using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class BagFullTip : UiPanelBase
{
	private class EChildType
	{
		public const int ItemAdjustPanel = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void SetAdjustPanelVisible(bool isShow)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}
}
