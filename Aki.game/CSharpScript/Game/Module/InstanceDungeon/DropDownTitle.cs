using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class DropDownTitle : TitleItemBase<TakeWeedsDifficulty>
{
	private static class EDropDownTitleComponents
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

	public override void ShowTemp(TakeWeedsDifficulty data, DropDownItemBase<TakeWeedsDifficulty> selectedItemObj)
	{
		string text = ConfigMultiTextLang.GetLocalTextNew(data.Desc, (string)null) ?? "";
		string text2 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MowingPointMultiply", (string)null) ?? "", new string[1] { (data.Magnification / 100).ToString() });
		GetText(0).SetText(text + "•" + text2, true);
	}
}
