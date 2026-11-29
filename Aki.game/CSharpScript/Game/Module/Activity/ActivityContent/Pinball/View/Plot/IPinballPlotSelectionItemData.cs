using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public interface IPinballPlotSelectionItemData
{
	int OptionIndex { get; set; }

	Action<int> OptionDelegate { get; set; }
}
