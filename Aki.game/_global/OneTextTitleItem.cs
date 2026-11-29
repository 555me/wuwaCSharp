using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class OneTextTitleItem : TitleItemBase<TableTextArgNew>
{
	private class ECompDefine
	{
		public const int Title = 0;
	}

	public OneTextTitleItem(UUIItem uiItem)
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

	public override void ShowTemp(TableTextArgNew data, DropDownItemBase<TableTextArgNew> selectedItemObj)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TextKey, data.Params);
	}
}
