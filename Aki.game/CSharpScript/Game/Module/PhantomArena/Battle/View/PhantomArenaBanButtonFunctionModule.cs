using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaBanButtonFunctionModule
{
	protected Dictionary<UUIButtonComponent, HashSet<string>> ButtonMap = new Dictionary<UUIButtonComponent, HashSet<string>>();

	private void RefreshButtonState(UUIButtonComponent button)
	{
		if (ButtonMap.TryGetValue(button, out HashSet<string> value))
		{
			if (value != null && value.Count > 0)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			else
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
		}
	}

	private void OnBanButton(UUIButtonComponent button, string reason)
	{
		if (ButtonMap.TryGetValue(button, out HashSet<string> value) && value != null)
		{
			value.Add(reason);
			RefreshButtonState(button);
		}
	}

	private void OnResumeButton(UUIButtonComponent button, string reason)
	{
		if (ButtonMap.TryGetValue(button, out HashSet<string> value) && value != null)
		{
			value.Remove(reason);
			RefreshButtonState(button);
		}
	}

	public void RegisterButton(UUIButtonComponent button)
	{
		ButtonMap[button] = new HashSet<string>();
	}

	public void BanButton(UUIButtonComponent button, string reason)
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "外部禁用单个按钮", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		OnBanButton(button, reason);
	}

	public void ResumeButton(UUIButtonComponent button, string reason)
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "外部恢复单个按钮", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		OnResumeButton(button, reason);
	}

	public void BanButtonList(string reason)
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "外部禁用全部按钮", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		foreach (UUIButtonComponent key in ButtonMap.Keys)
		{
			OnBanButton(key, reason);
		}
	}

	public void ResumeButtonList(string reason)
	{
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "外部恢复全部按钮", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		foreach (UUIButtonComponent key in ButtonMap.Keys)
		{
			OnResumeButton(key, reason);
		}
	}
}
