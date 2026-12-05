using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FunctionalPanelConditionLock : UiPanelBase
{
	private class ERedComponents
	{
		public const int Sprite = 0;

		public const int Txt = 1;

		public const int Button = 2;
	}

	public Action? ButtonCallBack { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(ButtonCallBackInternal));
		BtnBindInfo = list2;
	}

	public void SetTextByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetTextByText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public UUISprite GetIconSprite()
	{
		return GetSprite(0);
	}

	public void SetSpriteVisible(bool bVisible)
	{
		((UUIItem)GetSprite(0)).SetUIActive(bVisible);
	}

	public void SetButtonVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(bVisible);
	}

	private void ButtonCallBackInternal()
	{
		ButtonCallBack?.Invoke();
	}
}
