using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public interface IShowVideoCgConfig
{
	IMovieBackgroundFadeData? BackgroundFade { get; set; }

	bool? RemainViewWhenEnd { get; set; }

	bool? InPlot { get; set; }

	IProgramSpecialConfigBase? ProgramSpecialConfig { get; set; }

	List<IProgramSpecialConfigBase>? ProgramSpecialConfigs { get; set; }

	float? Mp4FadeOutTime { get; set; }

	float? Mp4FadeInTime { get; set; }

	float? BlackBorderFadeOutTime { get; set; }

	SetBlendAnim? Mp4BlendAnim { get; set; }

	IPlayMovieEndFadeInScreen? EndFadeInScreen { get; set; }

	bool? SeamlessEndOnTick { get; set; }

	EVideoSkipType SkipType { get; set; }

	Action? SkipCallback { get; set; }
}
