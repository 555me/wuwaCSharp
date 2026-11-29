using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class KeySettingPanelResetButton : UiPanelBase
{
	public class EComponent
	{
		public const int Button = 0;

		public const int TxtConfirm = 1;

		public const int RedDot = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	public void SetConfirmText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}
}
