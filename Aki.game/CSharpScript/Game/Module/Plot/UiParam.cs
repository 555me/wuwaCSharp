using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class UiParam
{
	public EUiViewName? ViewName { get; set; }

	public EPlotLowLevelPosition? Position { get; set; }

	public bool? DisableAnim { get; set; }

	public EPlotTextWidthType? TextWidth { get; set; }

	public Dictionary<int, string>? TipsTalkTexturePaths { get; set; }

	public Nullable ChapterState { get; set; }

	public bool? ResumeTimeDilation { get; set; }

	public bool? HideAllUi { get; set; }

	public AActor? AudioAttachActor { get; set; }
}
