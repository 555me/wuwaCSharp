using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRoleTalkItem : UiPanelBase
{
	private class EComponents
	{
		public const int PnlSpineParent = 0;

		public const int TxtName = 1;

		public const int TxtScroll = 2;

		public const int TxtContent = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(string roleName, string content, bool showSpine)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(showSpine);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(roleName);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(content, true);
		}
	}
}
