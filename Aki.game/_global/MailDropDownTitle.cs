using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class MailDropDownTitle : TitleItemBase<MailFilter>
{
	private class EComponents
	{
		public const int TxtName = 0;

		public const int TxtCount = 1;
	}

	public MailDropDownTitle(UUIItem uiItem)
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
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void ShowTemp(MailFilter data, DropDownItemBase<MailFilter> selectedItemObj)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		MailDropDownItem mailDropDownItem = selectedItemObj as MailDropDownItem;
		GetText(1).SetText(mailDropDownItem.GetTitleText(), true);
	}
}
