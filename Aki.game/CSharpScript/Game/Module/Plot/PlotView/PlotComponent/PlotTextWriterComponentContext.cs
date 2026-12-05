using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotTextWriterComponentContext
{
	public UUIText? TextComponent { get; set; }

	public UUIEffectTextAnimation? TextAnimComp { get; set; }

	public ULGUIPlayTweenComponent? TweenComp { get; set; }

	public Action? OnAnimCompleteDelegate { get; set; }

	public Action? OnStopDelegate { get; set; }
}
