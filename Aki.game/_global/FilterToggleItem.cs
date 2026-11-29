using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FilterToggleItem : UiPanelBase
{
	private class EFilterToggleComp
	{
		public const int Toggle = 0;
	}

	private UUIExtendToggle? Toggle;

	private Action<EToggleState>? ToggleFunction;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChange);
		}
		Toggle = null;
		ToggleFunction = null;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ToggleFunction?.Invoke(state);
	}

	public void SetFunction(Action<EToggleState> toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleStateForce(state, false, false, false);
		}
	}

	public UUIItem? GetFilterToggleItem()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)toggle).RootUIComp.Get();
	}
}
