using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SwordControlFlightDirectionButton : UiPanelBase
{
	private enum EChildType
	{
		Button,
		StateHolder
	}

	private UUIButtonComponent? Button;

	private bool HasPressedInput;

	public Action? OnPressCallback { get; set; }

	public Action? OnReleaseCallback { get; set; }

	public bool IsPressed => HasPressedInput;

	public SwordControlFlightDirectionButton()
	{
		SkipDestroyActor = true;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISelectableStateHolder));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Button = GetButton(0);
		BindButtonEvent();
	}

	protected override void OnBeforeDestroy()
	{
		if (HasPressedInput)
		{
			HasPressedInput = false;
			OnReleaseCallback?.Invoke();
		}
		UnBindButtonEvent();
		Button = null;
	}

	private void BindButtonEvent()
	{
		UUIButtonComponent? button = Button;
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)OnPressButton);
		}
		UUIButtonComponent? button2 = Button;
		if (button2 != null)
		{
			button2.OnPointUpCallBack.Bind((Action)OnReleaseButton);
		}
		UUIButtonComponent? button3 = Button;
		if (button3 != null)
		{
			button3.OnPointCancelCallBack.Bind((Action)OnReleaseButton);
		}
	}

	private void UnBindButtonEvent()
	{
		UUIButtonComponent? button = Button;
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button2 = Button;
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button3 = Button;
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnPointCancelCallBack).Unbind();
		}
	}

	private void OnPressButton()
	{
		if (!HasPressedInput)
		{
			HasPressedInput = true;
			OnPressCallback?.Invoke();
		}
	}

	private void OnReleaseButton()
	{
		if (HasPressedInput)
		{
			HasPressedInput = false;
			OnReleaseCallback?.Invoke();
		}
	}
}
