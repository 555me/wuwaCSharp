using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPresetApplyButton : UiPanelBase
{
	private enum EComponents
	{
		ConfirmBtn,
		ConfirmTxt,
		RedDotItem
	}

	private Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		ClickCallback = null;
	}

	public void SetClickCallback(Action clickCallback)
	{
		ClickCallback = clickCallback;
	}

	public void RefreshState(EMechaDiyPresetActionButtonState state, bool isRequesting)
	{
		var (uiActive, flag, text) = state switch
		{
			EMechaDiyPresetActionButtonState.Save => (true, true, "Mecha_DIYTemplate_Btn_Save_Name"), 
			EMechaDiyPresetActionButtonState.Apply => (true, true, "Mecha_DIYTemplate_Btn_Confirm_Name"), 
			EMechaDiyPresetActionButtonState.NotApplicable => (true, false, "Mecha_DIYTemplate_Btn_CannotApply_Name"), 
			EMechaDiyPresetActionButtonState.NotSavable => (true, false, "Mecha_DIYTemplate_Btn_CannotSave_Name"), 
			_ => (false, false, string.Empty), 
		};
		SetUiActive(uiActive);
		if (!string.IsNullOrEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), text);
		}
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(flag && !isRequesting);
		GetItem(2).SetUIActive(false);
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}
}
