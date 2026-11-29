using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballPlotOptionItemData : IPinballPlotOptionItemData
{
	public int OptionIndex { get; set; }

	public TableTextArgNew OptionText { get; set; }

	public Action<int> OptionDelegate { get; set; }
}
