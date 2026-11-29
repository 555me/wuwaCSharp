using System;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using UnrealEngine;

public class PlotAutoPlayComponentContext : IPlotAutoPlayComponentContext
{
	public UUIExtendToggle Toggle { get; set; }

	public float WaitTime { get; set; }

	public string? AutoInSeqName { get; set; }

	public string? AutoOutSeqName { get; set; }

	public Func<bool> CheckTalkFinishedDelegate { get; set; }

	public Action ContinueToNextTalkDelegate { get; set; }
}
