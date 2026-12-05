using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCardRefreshBtn : UiPanelBase
{
	private enum EComponents
	{
		RefreshBtn,
		TxtNum,
		PnlNum
	}

	private Action? RefreshCallback;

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
		span2[num] = (0, new Action(OnClickRefresh));
		BtnBindInfo = list2;
	}

	public void SetRefreshCallback(Action callback)
	{
		RefreshCallback = callback;
	}

	public void RefreshRemain(int remainNum)
	{
		bool flag = remainNum <= 0;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!flag);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		GetText(1).SetText(remainNum.ToString(), true);
	}

	private void OnClickRefresh()
	{
		RefreshCallback?.Invoke();
	}

	public void SetInteractive(bool bInteractive)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(bInteractive);
	}
}
