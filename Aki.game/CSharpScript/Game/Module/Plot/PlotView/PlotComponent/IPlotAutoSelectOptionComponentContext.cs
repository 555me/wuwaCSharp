using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public interface IPlotAutoSelectOptionComponentContext
{
	UUISliderComponent? OptionLimitBar { get; set; }

	UUISliderComponent? AutoSelectTimeBar { get; set; }

	UUIItem? ImportantList { get; set; }

	UUITexture? ImportantOptionTipsIcon { get; set; }

	UUIText? ImportantOptionTipsText { get; set; }

	Func<ITalkItem?>? GetCurrentContentDelegate { get; set; }

	Func<PlotOptionItem?>? GetSelectedOptionDelegate { get; set; }

	Func<PlotOptionItem[]?>? GetOptionItemsDelegate { get; set; }

	Func<float>? GetAudioRemainingTimeDelegate { get; set; }

	Func<float>? GetAutoSelectExtraWaitTimeDelegate { get; set; }

	Action<int>? SelectOptionByIndexDelegate { get; set; }

	Action<string, UUITexture>? SetTextureByPathDelegate { get; set; }

	Action? RefreshAutoPlayButtonDelegate { get; set; }
}
