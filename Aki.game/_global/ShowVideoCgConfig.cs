using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class ShowVideoCgConfig : IShowVideoCgConfig
{
	public IMovieBackgroundFadeData? BackgroundFade { get; set; }

	public bool? RemainViewWhenEnd { get; set; }

	public bool? InPlot { get; set; }

	public IProgramSpecialConfigBase? ProgramSpecialConfig { get; set; }

	public List<IProgramSpecialConfigBase>? ProgramSpecialConfigs { get; set; }

	public float? Mp4FadeOutTime { get; set; }

	public float? Mp4FadeInTime { get; set; }

	public float? BlackBorderFadeOutTime { get; set; }

	public SetBlendAnim? Mp4BlendAnim { get; set; }

	public IPlayMovieEndFadeInScreen? EndFadeInScreen { get; set; }

	public bool? SeamlessEndOnTick { get; set; }

	public EVideoSkipType SkipType { get; set; }

	public Action? SkipCallback { get; set; }
}
