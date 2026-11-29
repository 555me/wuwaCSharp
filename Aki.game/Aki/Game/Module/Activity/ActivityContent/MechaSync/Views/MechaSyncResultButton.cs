using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

internal class MechaSyncResultButton : UiPanelBase
{
	private enum EComponents
	{
		BtnSelf,
		TxtName,
		ItemRedDot
	}

	private string Text = string.Empty;

	private Action? ClickedCallBack;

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
		span2[num] = (0, new Action(OnClickSelf));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RefreshText();
	}

	public void SetText(string text)
	{
		Text = text;
		RefreshText();
	}

	public void SetRedDotVisible(bool isVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isVisible);
		}
	}

	public void SetClickCallBack(Action callBack)
	{
		ClickedCallBack = callBack;
	}

	private void RefreshText()
	{
		if (!string.IsNullOrEmpty(Text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), Text);
		}
	}

	private void OnClickSelf()
	{
		ClickedCallBack?.Invoke();
	}
}
