using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPresetTabItem : UiPanelBase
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

	private EMechaDiyPresetMode Mode;

	private bool IsSelected;

	private Action<EMechaDiyPresetMode>? TabClickCallback;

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
		TabClickCallback = null;
	}

	public void SetFuncClickCallback(Action<EMechaDiyPresetMode> callback)
	{
		TabClickCallback = callback;
	}

	public void Refresh(EMechaDiyPresetMode mode, bool isSelected)
	{
		Mode = mode;
		IsSelected = isSelected;
		string textStringId = mode switch
		{
			EMechaDiyPresetMode.Custom => "Mecha_DIYTemplate_Tab_Player_Name", 
			EMechaDiyPresetMode.Recommended => "Mecha_DIYTemplate_Tab_Recommended_Name", 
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
			TabClickCallback?.Invoke(Mode);
		}
	}
}
