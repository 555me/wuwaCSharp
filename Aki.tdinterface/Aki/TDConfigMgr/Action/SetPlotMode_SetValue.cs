namespace Aki.TDConfigMgr.Action;

public class SetPlotMode_SetValue
{
	public string Mode;

	public bool? IsSwitchMainRole;

	public bool? UseFlowCamera;

	public bool? Interruptible;

	public bool? NoSkip;

	public bool? DisableAutoFadeOut;

	public bool? WaitForPlayerMotionEnd;

	public bool? NoUiEnterAnimation;

	public FadeInScreen? FastFadeIn;

	public bool? KeepMainRolePose;

	public IPromptStyleBase? PromptStyle;

	public ISubtitleStyleBase? SubtitleStyle;

	public IPhoneMessageConfig? PhoneMessageConfig;

	public int? SystemGameDialogConfigId;

	public EMainCharacterSkin? MainCharacterSkin;

	public IPlotFilmModeConfig? FilmModeConfig;

	public EOverrideAudioLevel? OverrideAudioLevel;

	public bool? Mp4Mode;

	public IEntityControlConfig? EntityControlConfig;

	public IVisualNovelConfig? VisualNovelConfig;

	public IPlotModeUiStyleLevelD? UiStyle;

	public IPlotAudioConfig? AudioConfig;

	public IPlotRenderConfig? RenderConfig;
}
