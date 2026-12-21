using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;

public class VideoParamHub : IVideoParamHub
{
	public VideoData VideoDataConf
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Action? VideoCloseCb { get; set; }

	public IMovieBackgroundFadeData? BackgroundColor { get; set; }

	public bool? RemainViewWhenEnd { get; set; }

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
