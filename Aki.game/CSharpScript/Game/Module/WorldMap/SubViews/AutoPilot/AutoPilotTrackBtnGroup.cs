using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.AutoPilot;

public class AutoPilotTrackBtnGroup : UiPanelBase
{
	public static class EComponents
	{
		public const int BtnCancel = 0;

		public const int BtnGoQuick = 1;
	}

	public Action? BtnGoQuickCallback { get; set; }

	public Action? BtnCancelCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCancel));
		num++;
		span2[num] = (1, new Action(OnBtnGoQuick));
		BtnBindInfo = list2;
	}

	private void OnBtnCancel()
	{
		BtnCancelCallback?.Invoke();
	}

	private void OnBtnGoQuick()
	{
		BtnGoQuickCallback?.Invoke();
	}

	public void SetBtnGoQuickEnable(bool isEnable)
	{
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isEnable);
		}
	}
}
