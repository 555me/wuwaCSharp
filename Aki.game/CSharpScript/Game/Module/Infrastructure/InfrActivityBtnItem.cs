using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrActivityBtnItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;

		public const int PanelRedPoint = 2;
	}

	private Action ButtonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		ButtonFunction?.Invoke();
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetText(string text)
	{
		GetText(1).ShowTextNew(text);
	}

	public void SetRedPointVisible(bool visible)
	{
		GetItem(2).SetUIActive(visible);
	}
}
