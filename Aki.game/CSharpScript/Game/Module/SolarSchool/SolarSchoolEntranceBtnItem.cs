using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEntranceBtnItem : UiPanelBase
{
	private class EComponents
	{
		public const int Btn = 0;

		public const int NumText = 1;

		public const int RedDotItem = 2;

		public const int TimeTipsItem = 3;

		public const int TimeText = 4;
	}

	private Action? ClickCallback;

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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetEnable(bool enable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).SetEnable(enable);
		}
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void SetTimeTextVisible(bool bVisible)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(bVisible);
		}
	}

	public void SetNumText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTimeText(string text)
	{
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnBtnClick()
	{
		ClickCallback?.Invoke();
	}
}
