using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeActivityNormalInstButton : UiPanelBase
{
	private class EComponents
	{
		public const int BtnConfirm = 0;

		public const int TxtConfirm = 1;

		public const int ItemRedDot = 2;

		public const int PanelProcessing = 3;
	}

	private Action? ButtonCallbackInternal;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonCallback));
		BtnBindInfo = list2;
	}

	private void ButtonCallback()
	{
		ButtonCallbackInternal?.Invoke();
	}

	public void SetButtonCallback(Action callback)
	{
		ButtonCallbackInternal = callback;
	}

	public void SetProcessingState(bool bVisible)
	{
		GetItem(3).SetUIActive(bVisible);
	}
}
