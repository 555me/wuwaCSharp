using System;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotTextAudioComponentContext
{
	public Action? OnAudioStartDelegate { get; set; }

	public Action? OnAudioEndDelegate { get; set; }

	public Action? OnAudioLoadTimeoutDelegate { get; set; }
}
