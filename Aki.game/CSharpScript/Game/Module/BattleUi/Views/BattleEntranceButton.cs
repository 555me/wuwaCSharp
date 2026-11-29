using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleEntranceButton : BattleVisibleChildView
{
	private enum EChildType
	{
		Button,
		RedDotItem
	}

	private enum EVisibleReason
	{
		Default,
		FunctionOpen,
		Gamepad,
		Gm,
		Other
	}

	private Action? OnClicked;

	private ERedDotName? RedDotName;

	protected EFunctionType? FunctionType;

	protected bool? HideInGamepad;

	protected bool? HideByRoleConfig;

	private Func<bool>? GetCurrentOtherHideCall;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedOnlineButton));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		if (param != null)
		{
			if (!(param is EntranceButtonParameter entranceButtonParameter))
			{
				throw new InvalidCastException();
			}
			HideInGamepad = entranceButtonParameter.HideInGamepad;
			HideByRoleConfig = entranceButtonParameter.HideByRoleConfig;
			ERedDotName? redDotName = entranceButtonParameter.RedDotName;
			if (redDotName.HasValue)
			{
				RedDotName = redDotName;
				RedDotController.Instance.BindRedDot(redDotName.Value, GetItem(1));
			}
			InitChildType(entranceButtonParameter.ChildType);
			EFunctionType? functionType = entranceButtonParameter.FunctionType;
			if (functionType.HasValue)
			{
				FunctionType = functionType;
				SetFunctionOpen(functionType.Value, FunctionModel.Instance.IsOpen((int)functionType.Value));
			}
		}
	}

	public override void Reset()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
		OnClicked = null;
		base.Reset();
	}

	public void SetFunctionOpen(EFunctionType functionType, bool isOpen)
	{
		if (functionType == FunctionType)
		{
			SetVisible(1, isOpen);
			SetOtherHide(GetCurrentOtherHideCall?.Invoke() ?? false);
		}
	}

	public void SetGetOtherHideCallCall(Func<bool> callBack)
	{
		GetCurrentOtherHideCall = callBack;
	}

	public virtual void SetGamepadHide(bool isGamepad)
	{
		if (HideInGamepad == true)
		{
			SetVisible(2, !isGamepad);
		}
	}

	public void SetOtherHide(bool isHide)
	{
		SetVisible(4, !isHide);
	}

	public void SetGmHide(bool isHide)
	{
		SetVisible(3, !isHide);
	}

	public void BindOnClicked(Action onClicked)
	{
		OnClicked = onClicked;
	}

	protected void OnClickedOnlineButton()
	{
		OnClicked?.Invoke();
	}
}
