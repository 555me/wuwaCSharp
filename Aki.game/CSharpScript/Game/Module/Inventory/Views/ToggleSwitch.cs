using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Inventory.Views;

public class ToggleSwitch : UiPanelBase
{
	public Action<EToggleState>? OnClickedSwitch;

	public Func<EToggleState, bool>? OnCheckCanChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickedBtnSwitch)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CheckCanChange);
	}

	private bool CheckCanChange()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (OnCheckCanChange != null)
		{
			EToggleState toggleState = GetExtendToggle(0).GetToggleState();
			return OnCheckCanChange(toggleState);
		}
		return true;
	}

	private void OnClickedBtnSwitch(EToggleState toggleState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (OnClickedSwitch != null)
		{
			EToggleState toggleState2 = GetExtendToggle(0).GetToggleState();
			OnClickedSwitch(toggleState2);
		}
	}

	public void SetConfigType(PhantomSettingType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		string textStringId = (((int)type == 0) ? "PhantomProject_LockProjectTip" : "PhantomProject_DiscardProjectTip");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
	}

	public void SetConfigState(bool isOn)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isOn ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}
}
