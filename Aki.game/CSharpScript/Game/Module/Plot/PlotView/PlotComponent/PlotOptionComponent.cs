using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotOptionComponent
{
	private bool IsVisible;

	protected List<ITalkOption> Options = new List<ITalkOption>();

	private Action<ITalkOption[]>? OptionsRefreshDelegate;

	private Action? OptionsShowDelegate;

	private Action? OptionsHideDelegate;

	public void Init(PlotOptionComponentContext context)
	{
		OptionsRefreshDelegate = context.OptionsRefreshDelegate;
		OptionsShowDelegate = context.OptionsShowDelegate;
		OptionsHideDelegate = context.OptionsHideDelegate;
	}

	public void RefreshOptions(ITalkOption[] options)
	{
		Options = new List<ITalkOption>(options);
		OptionsRefreshDelegate?.Invoke(options);
	}

	public void ShowOptions()
	{
		if (!IsVisible)
		{
			OptionsShowDelegate?.Invoke();
			IsVisible = true;
		}
	}

	public void HideOptions()
	{
		if (IsVisible)
		{
			OptionsHideDelegate?.Invoke();
			IsVisible = false;
		}
	}

	public void SelectOption(int optionIndex)
	{
		List<ITalkOption> options = Options;
		ITalkOption val = default;
		if (optionIndex < options.Count && ListExtensions.TryGetValue<ITalkOption>((IReadOnlyList<ITalkOption>)options, optionIndex, ref val))
		{
			FlowController.Instance.FlowShowTalk.SelectOption(optionIndex, val.Actions);
		}
	}
}
