using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpRecharge37InfoItem : UiPanelBase
{
	private Action? HelpCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickHelp)) };
	}

	public void SetScore(int score)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{score}", true);
		}
	}

	public void SetHelpVisible(bool visible)
	{
		SetButtonUiActive(3, visible);
	}

	public void SetHelpCallback(Action callback)
	{
		HelpCallback = callback;
	}

	private void OnClickHelp()
	{
		HelpCallback?.Invoke();
	}
}
