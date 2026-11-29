using System;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotWaitingProxyComponentContext
{
	public Action? OnWaitingStartDelegate { get; set; }

	public Action? OnWaitingCompleteDelegate { get; set; }

	public Action? OnWaitingCancelDelegate { get; set; }
}
