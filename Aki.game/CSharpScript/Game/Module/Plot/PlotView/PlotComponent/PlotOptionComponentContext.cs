using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotOptionComponentContext
{
	public Action<ITalkOption[]>? OptionsRefreshDelegate { get; set; }

	public Action? OptionsShowDelegate { get; set; }

	public Action? OptionsHideDelegate { get; set; }
}
