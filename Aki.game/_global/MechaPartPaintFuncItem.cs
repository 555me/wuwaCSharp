using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaPartPaintFuncItem : UiPanelBase
{
	private enum EComponent
	{
		Toggle,
		NormalPnl,
		NormalIconSprite,
		SelectPnl,
		SelectIconSprite,
		FuncText
	}

	private EMechaPaintFunc Func = EMechaPaintFunc.Dye;

	private bool IsSelected;

	private Action<EMechaPaintFunc>? FuncClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		FuncClickCallback = null;
	}

	public void SetFuncClickCallback(Action<EMechaPaintFunc> callback)
	{
		FuncClickCallback = callback;
	}

	public void Refresh(EMechaPaintFunc func, bool isSelected)
	{
		Func = func;
		IsSelected = isSelected;
		string textStringId = func switch
		{
			EMechaPaintFunc.Dye => "MechaDiy_PaintFuncDye", 
			EMechaPaintFunc.Chroma => "MechaDiy_PaintFuncChroma", 
			_ => string.Empty, 
		};
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isSelected);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(isSelected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private bool CanExecuteChange()
	{
		return !IsSelected;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			FuncClickCallback?.Invoke(Func);
		}
	}
}
