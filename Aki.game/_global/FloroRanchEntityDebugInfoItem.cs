using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchEntityDebugInfoItem : UiPanelBase
{
	private class EComponent
	{
		public const int InfoText = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(FloroRanchEntityBase? entity)
	{
		UUIText text = GetText(0);
		if (entity == null)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		text.SetText(entity.DebugUiShowInfo(), true);
	}
}
