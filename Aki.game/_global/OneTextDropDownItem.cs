using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class OneTextDropDownItem : DropDownItemBase<TableTextArgNew>
{
	private class ECompDefine
	{
		public const int Toggle = 0;

		public const int Content = 1;
	}

	public OneTextDropDownItem(UUIItem uiItem)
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

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(TableTextArgNew tableText)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), tableText.TextKey, tableText.Params);
	}
}
