namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetPlotModeT
{
	public string Mode { get; set; }

	public bool IsSwitchMainRole { get; set; }

	public bool UseFlowCamera { get; set; }

	public bool Interruptible { get; set; }

	public bool NoSkip { get; set; }

	public bool DisableAutoFadeOut { get; set; }

	public bool WaitForPlayerMotionEnd { get; set; }

	public bool NoUiEnterAnimation { get; set; }

	public IFadeInScreenT FastFadeIn { get; set; }

	public bool KeepMainRolePose { get; set; }

	public TPromptStyleUnion PromptStyle { get; set; }

	public TSubtitleStyleUnion SubtitleStyle { get; set; }

	public IPhoneMessageConfigT PhoneMessageConfig { get; set; }

	public int SystemGameDialogConfigId { get; set; }

	public EMainCharacterSkin MainCharacterSkin { get; set; }

	public IPlotFilmModeConfigT FilmModeConfig { get; set; }

	public EOverrideAudioLevel OverrideAudioLevel { get; set; }

	public bool Mp4Mode { get; set; }

	public IEntityControlConfigT EntityControlConfig { get; set; }

	public IVisualNovelConfigT VisualNovelConfig { get; set; }

	public IPlotModeUiStyleLevelDT UiStyle { get; set; }

	public IPlotAudioConfigT AudioConfig { get; set; }

	public ushort NullMask { get; set; }

	public ISetPlotModeT()
	{
		Mode = null;
		IsSwitchMainRole = false;
		UseFlowCamera = false;
		Interruptible = false;
		NoSkip = false;
		DisableAutoFadeOut = false;
		WaitForPlayerMotionEnd = false;
		NoUiEnterAnimation = false;
		FastFadeIn = null;
		KeepMainRolePose = false;
		PromptStyle = null;
		SubtitleStyle = null;
		PhoneMessageConfig = null;
		SystemGameDialogConfigId = 0;
		MainCharacterSkin = EMainCharacterSkin.Uniform;
		FilmModeConfig = null;
		OverrideAudioLevel = EOverrideAudioLevel.LevelA;
		Mp4Mode = false;
		EntityControlConfig = null;
		VisualNovelConfig = null;
		UiStyle = null;
		AudioConfig = null;
		NullMask = 0;
	}
}
