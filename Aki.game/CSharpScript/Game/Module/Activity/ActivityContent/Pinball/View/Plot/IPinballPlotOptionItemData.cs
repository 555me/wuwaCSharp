using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public interface IPinballPlotOptionItemData
{
	int OptionIndex { get; set; }

	TableTextArgNew OptionText { get; set; }

	Action<int> OptionDelegate { get; set; }
}
