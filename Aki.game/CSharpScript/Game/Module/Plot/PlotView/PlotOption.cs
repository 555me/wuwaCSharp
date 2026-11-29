using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotOption
{
	public required ITalkOption Config;

	public required bool ConditionCheck;

	public Action? OnClick;
}
