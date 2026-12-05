using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class CostInfoItem : UiPanelBase
{
	private class ECostItemComp
	{
		public const int BtnTitle = 0;

		public const int TextNum = 1;
	}

	private Action? OnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickTitle));
		BtnBindInfo = list2;
	}

	private void OnClickTitle()
	{
		OnClickCb?.Invoke();
	}

	public void SetOnClickCb(Action cb)
	{
		OnClickCb = cb;
	}
}
