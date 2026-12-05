using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchBuffRemindDayItem : UiPanelBase
{
	private class EComponent
	{
		public const int RemindTimeText = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(FloroRanchBuffData? buffData)
	{
		if (buffData == null)
		{
			GetRootItem().SetUIActive(false);
			return;
		}
		GetArtText(0).SetText(buffData.RemindDay.ToString());
		GetRootItem().SetUIActive(true);
	}
}
