using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FocusModeToggle : UiPanelBase
{
	private class EChildComponent
	{
		public const int Toggle = 0;

		public const int ToggleText = 1;
	}

	private bool ManualSetToggleState;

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
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
			((FScriptDelegate)extendToggle.OnPointUpCallBack).Unbind();
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
	}

	public void BindToggleCallback(Action<EToggleState> onToggleStateChange, Action<EToggleState> onPointUpCallBack)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add(onToggleStateChange);
			extendToggle.OnPointUpCallBack.Bind(onPointUpCallBack);
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
	}

	public void SetToggleState(bool bActive)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ManualSetToggleState = true;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(bActive ? 1 : 0), true, false, false);
		}
		ManualSetToggleState = false;
	}

	public void SetButtonText(string textTableId)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textTableId);
	}

	private bool CanToggleExecuteChange()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		Nullable val = ((extendToggle != null) ? new Nullable(extendToggle.GetToggleState()) : ((Nullable)null));
		if (!ManualSetToggleState)
		{
			return val == (Nullable)1;
		}
		return true;
	}
}
