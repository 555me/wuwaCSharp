using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotAutoSelectOptionComponentContext : IPlotAutoSelectOptionComponentContext
{
	public UUISliderComponent? OptionLimitBar { get; set; }

	public UUISliderComponent? AutoSelectTimeBar { get; set; }

	public UUIItem? ImportantList { get; set; }

	public UUITexture? ImportantOptionTipsIcon { get; set; }

	public UUIText? ImportantOptionTipsText { get; set; }

	public Func<ITalkItem?>? GetCurrentContentDelegate { get; set; }

	public Func<PlotOptionItem?>? GetSelectedOptionDelegate { get; set; }

	public Func<PlotOptionItem[]?>? GetOptionItemsDelegate { get; set; }

	public Func<float>? GetAudioRemainingTimeDelegate { get; set; }

	public Func<float>? GetAutoSelectExtraWaitTimeDelegate { get; set; }

	public Action<int>? SelectOptionByIndexDelegate { get; set; }

	public Action<string, UUITexture>? SetTextureByPathDelegate { get; set; }

	public Action? RefreshAutoPlayButtonDelegate { get; set; }
}
