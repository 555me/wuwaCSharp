using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;

public interface IVideoParamHub
{
	VideoData VideoDataConf { get; set; }

	Action? VideoCloseCb { get; set; }

	IMovieBackgroundFadeData? BackgroundColor { get; set; }

	bool? RemainViewWhenEnd { get; set; }

	IProgramSpecialConfigBase? ProgramSpecialConfig { get; set; }

	float? Mp4FadeOutTime { get; set; }

	float? Mp4FadeInTime { get; set; }

	float? BlackBorderFadeOutTime { get; set; }

	SetBlendAnim? Mp4BlendAnim { get; set; }

	bool? SeamlessEndOnTick { get; set; }

	EVideoSkipType SkipType { get; set; }

	Action? SkipCallback { get; set; }
}
