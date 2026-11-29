using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class DropDownItem : DropDownItemBase<ActivityEntranceDropDownContentData>
{
	private class EDropDownItemComponent
	{
		public const int TogOption = 0;

		public const int TxtOption = 1;
	}

	public DropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnShowDropDownItemBase(ActivityEntranceDropDownContentData data)
	{
		string text = data.GetTogOptionText() ?? "";
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	protected override UUIExtendToggle GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}
}
