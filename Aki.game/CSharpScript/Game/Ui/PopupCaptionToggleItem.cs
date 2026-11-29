using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class PopupCaptionToggleItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Name = 1;
	}

	protected Action<EToggleState> OnClickToggleCallback;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnClickToggleCallback?.Invoke(state);
	}

	public void SetClickToggleCallback(Action<EToggleState> callback)
	{
		OnClickToggleCallback = callback;
	}

	public void SetNameText(string name)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
	}

	public EToggleState GetToggleState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetExtendToggle(0).ToggleState;
	}

	public void InitToggleState(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(toggleState, false, false, true);
	}
}
