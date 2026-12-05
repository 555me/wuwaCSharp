using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityQuestTipsItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTips = 0;

		public const int ButtonGo = 1;
	}

	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ButtonClick));
		BtnBindInfo = list2;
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

	private void ButtonClick()
	{
		ButtonFunction?.Invoke();
	}

	public void SetRewardButtonVisible(bool state)
	{
		GetItem(1).SetUIActive(state);
	}

	public void SetRewardButtonFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}
}
