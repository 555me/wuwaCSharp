using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveBloodLockToggleItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 1;

		public const int Text = 2;
	}

	private Action<EToggleState>? OnToggleStateChangeCallback;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnToggleStateChange));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		OnToggleStateChangeCallback = null;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleStateChangeCallback?.Invoke(state);
	}

	public void SetToggleStateChangeCallback(Action<EToggleState> callback)
	{
		OnToggleStateChangeCallback = callback;
	}

	public void SetToggleState(EToggleState toggleState)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(toggleState, false, false, true);
		}
	}

	public Nullable GetToggleState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle == null)
		{
			return null;
		}
		return extendToggle.ToggleState;
	}

	public void SetText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, args);
	}
}
