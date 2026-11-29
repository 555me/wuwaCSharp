using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public interface IPlotAvgMoveComponentPlayContext
{
	IPlotAvgCharacterMove? AvgCharacter { get; set; }

	float StartPosition { get; set; }

	float EndPosition { get; set; }

	LTweenEase Ease { get; set; }

	float Duration { get; set; }
}
