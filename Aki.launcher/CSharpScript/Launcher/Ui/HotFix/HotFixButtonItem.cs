using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixButtonItem : LaunchComponentsAction
{
	private class EComponents
	{
		public const int Button = 0;

		public const int Text = 1;

		public const int Icon = 2;
	}

	public Action? Callback = () =>
	{
	};

	protected override void OnStart()
	{
		GetButton(0).OnClickCallBack.Bind((Action)OnClickCallback);
	}

	protected override void OnBeforeDestroy()
	{
		if (Callback != null)
		{
			Callback = null;
		}
		((FScriptDelegate)GetButton(0).OnClickCallBack).Unbind();
	}

	public void BindClickCallback(Action callback)
	{
		Callback = callback;
	}

	private void OnClickCallback()
	{
		if (Callback != null)
		{
			Callback();
		}
	}

	public void SetLocalText(string? tableId)
	{
		HotFixManager.SetLocalText(GetText(1), tableId);
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}
}
