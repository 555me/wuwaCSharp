using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class OperationPreferencesView : UiViewBase
{
	public OperationPreferencesView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCloseClick)),
			(1, new Action<EToggleState>(OnSwitchClick))
		};
	}

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)((MenuModel.Instance?.GetGamepadOperationPreferences() == true) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnSwitchClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool value = (int)state == 1;
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.GamepadOperationPreferences, value);
	}
}
