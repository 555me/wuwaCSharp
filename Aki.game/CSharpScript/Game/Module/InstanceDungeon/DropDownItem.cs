using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class DropDownItem : DropDownItemBase<TakeWeedsDifficulty>
{
	private static class EDropDownItemComponents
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

	protected override void OnShowDropDownItemBase(TakeWeedsDifficulty data)
	{
		string text = ConfigMultiTextLang.GetLocalTextNew(data.Desc, (string)null) ?? "";
		string text2 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MowingPointMultiply", (string)null) ?? "", new string[1] { (data.Magnification / 100).ToString() });
		GetText(1).SetText(text + "•" + text2, true);
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}
}
