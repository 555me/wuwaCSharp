using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class PlayMovie_SetValue
{
	public string VideoName;

	public IMovieBackgroundFadeData? BackgroundFade;

	public IProgramSpecialConfigBase? ProgramSpecialConfig;

	public List<IProgramSpecialConfigBase>? ProgramSpecialConfigs;

	public float? Mp4FadeOutTime;

	public float? Mp4FadeInTime;

	public float? BlackBorderFadeOutTime;

	public List<IMp4FrameEvent>? Mp4FrameEvents;

	public SetBlendAnim? Mp4BlendAnim;

	public IPlayMovieEndFadeInScreen? EndFadeInScreen;
}
