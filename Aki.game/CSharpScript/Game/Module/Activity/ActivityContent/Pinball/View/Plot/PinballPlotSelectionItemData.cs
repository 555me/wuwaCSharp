using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballPlotSelectionItemData : IPinballPlotSelectionItemData
{
	public int OptionIndex { get; set; }

	public Action<int> OptionDelegate { get; set; }
}
