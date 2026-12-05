using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class DropDownTitle : TitleItemBase<ActivityEntranceDropDownContentData>
{
	private class EDropDownTitleComponent
	{
		public const int TxtContent = 0;
	}

	public DropDownTitle(UUIItem uiItem)
		: base(uiItem)
	{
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

	public override void ShowTemp(ActivityEntranceDropDownContentData data, DropDownItemBase<ActivityEntranceDropDownContentData> selectedItemObj)
	{
		string dropDownText = data.GetDropDownText();
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(dropDownText, true);
		}
	}
}
