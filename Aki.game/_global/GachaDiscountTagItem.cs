using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaDiscountTagItem : UiPanelBase
{
	private enum EComponent
	{
		TextContent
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

	public void SetContent(string text)
	{
		GetText(0).SetText(text, true);
	}

	public void SetLocalText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}
}
