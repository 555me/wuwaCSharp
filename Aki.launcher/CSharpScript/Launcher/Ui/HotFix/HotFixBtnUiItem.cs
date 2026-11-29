using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixBtnUiItem : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int Button = 0;

		public const int Text = 1;

		public const int RedDot = 2;
	}

	public Action? Callback;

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

	public void SetText(string? tableId, params string[] args)
	{
		HotFixManager.SetLocalText(GetText(1), tableId, args);
	}

	public void BindClickCallback(Action callback)
	{
		Callback = callback;
	}

	protected void OnClickCallback()
	{
		if (Callback != null)
		{
			Callback();
		}
	}
}
