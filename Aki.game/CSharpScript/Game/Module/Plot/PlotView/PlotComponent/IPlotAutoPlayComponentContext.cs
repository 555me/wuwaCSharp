using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public interface IPlotAutoPlayComponentContext
{
	UUIExtendToggle Toggle { get; set; }

	float WaitTime { get; set; }

	Func<bool> CheckTalkFinishedDelegate { get; set; }

	Action ContinueToNextTalkDelegate { get; set; }
}
