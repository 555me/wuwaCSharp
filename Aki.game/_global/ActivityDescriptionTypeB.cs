using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityDescriptionTypeB : UiPanelBase
{
	private class EComponents
	{
		public const int TextContent = 0;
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

	public void SetContentByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void SetContentByText(string text)
	{
		GetText(0).SetText(text, true);
	}

	public void SetContentVisible(bool bVisible)
	{
		((UUIItem)GetText(0)).SetUIActive(bVisible);
	}
}
