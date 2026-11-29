using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleMorph.View;

public class GuYingXiongKaiSkillItem : UiPanelBase
{
	private enum EChildType
	{
		BtnClick
	}

	private int Index;

	private bool IsPress;

	private EInputAxis InputAxis = EInputAxis.None;

	private float InputValue;

	private Action<int>? OnPressCallback;

	public void RefreshByMoveType(int index, EInputAxis inputAxis, float inputValue, Action<int> onPressCallback)
	{
		Index = index;
		InputAxis = inputAxis;
		InputValue = inputValue;
		OnPressCallback = onPressCallback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		UUIButtonComponent? button = GetButton(0);
		button.OnPointDownCallBack.Bind((Action)OnButtonPressed);
		button.OnPointUpCallBack.Bind((Action)OnButtonReleased);
		button.OnPointCancelCallBack.Bind((Action)OnButtonReleased);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		IsPress = false;
		UUIButtonComponent? button = GetButton(0);
		((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
	}

	private void OnButtonPressed()
	{
		IsPress = true;
		InputController.Instance.InputAxis(InputAxis, InputValue);
		OnPressCallback?.Invoke(Index);
	}

	private void OnButtonReleased()
	{
		IsPress = false;
		InputController.Instance.InputAxis(InputAxis, 0f);
	}

	public void Tick(float delta)
	{
		if (IsPress)
		{
			InputController.Instance.InputAxis(InputAxis, InputValue);
		}
	}

	public void Press(bool isPress)
	{
		if (isPress != IsPress)
		{
			if (isPress)
			{
				OnButtonPressed();
			}
			else
			{
				OnButtonReleased();
			}
		}
	}
}
