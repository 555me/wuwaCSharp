using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetPlotMode : ActionParams
{
	private ISetPlotMode Instance;

	private FadeInScreen? _FastFadeInCache;

	private bool _FastFadeInInited;

	private Aki.TDConfigMgr.Action.IPromptStyleBase _PromptStyleCache;

	private bool _PromptStyleInited;

	private Aki.TDConfigMgr.Action.ISubtitleStyleBase _SubtitleStyleCache;

	private bool _SubtitleStyleInited;

	private IPhoneMessageConfig? _PhoneMessageConfigCache;

	private bool _PhoneMessageConfigInited;

	private IPlotFilmModeConfig? _FilmModeConfigCache;

	private bool _FilmModeConfigInited;

	private IEntityControlConfig? _EntityControlConfigCache;

	private bool _EntityControlConfigInited;

	private IVisualNovelConfig? _VisualNovelConfigCache;

	private bool _VisualNovelConfigInited;

	private IPlotModeUiStyleLevelD? _UiStyleCache;

	private bool _UiStyleInited;

	private IPlotAudioConfig? _AudioConfigCache;

	private bool _AudioConfigInited;

	private IPlotRenderConfig? _RenderConfigCache;

	private bool _RenderConfigInited;

	public virtual string Mode => Instance.Mode;

	public virtual bool? IsSwitchMainRole
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsSwitchMainRole;
		}
	}

	public virtual bool? UseFlowCamera
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.UseFlowCamera;
		}
	}

	public virtual bool? Interruptible
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Interruptible;
		}
	}

	public virtual bool? NoSkip
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.NoSkip;
		}
	}

	public virtual bool? DisableAutoFadeOut
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.DisableAutoFadeOut;
		}
	}

	public virtual bool? WaitForPlayerMotionEnd
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.WaitForPlayerMotionEnd;
		}
	}

	public virtual bool? NoUiEnterAnimation
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.NoUiEnterAnimation;
		}
	}

	public virtual FadeInScreen? FastFadeIn
	{
		get
		{
			if (_FastFadeInInited)
			{
				return _FastFadeInCache;
			}
			_FastFadeInInited = true;
			_FastFadeInCache = FadeInScreen.Create(Instance.FastFadeIn);
			return _FastFadeInCache;
		}
	}

	public virtual bool? KeepMainRolePose
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.KeepMainRolePose;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IPromptStyleBase PromptStyle
	{
		get
		{
			if (_PromptStyleInited)
			{
				return _PromptStyleCache;
			}
			_PromptStyleInited = true;
			_PromptStyleCache = ActionReadHelper.ReadSetPlotMode_PromptStyle(Instance);
			return _PromptStyleCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ISubtitleStyleBase SubtitleStyle
	{
		get
		{
			if (_SubtitleStyleInited)
			{
				return _SubtitleStyleCache;
			}
			_SubtitleStyleInited = true;
			_SubtitleStyleCache = ActionReadHelper.ReadSetPlotMode_SubtitleStyle(Instance);
			return _SubtitleStyleCache;
		}
	}

	public virtual IPhoneMessageConfig? PhoneMessageConfig
	{
		get
		{
			if (_PhoneMessageConfigInited)
			{
				return _PhoneMessageConfigCache;
			}
			_PhoneMessageConfigInited = true;
			_PhoneMessageConfigCache = IPhoneMessageConfig.Create(Instance.PhoneMessageConfig);
			return _PhoneMessageConfigCache;
		}
	}

	public virtual int? SystemGameDialogConfigId
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.SystemGameDialogConfigId;
		}
	}

	public virtual EMainCharacterSkin? MainCharacterSkin
	{
		get
		{
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			return (EMainCharacterSkin)Instance.MainCharacterSkin;
		}
	}

	public virtual IPlotFilmModeConfig? FilmModeConfig
	{
		get
		{
			if (_FilmModeConfigInited)
			{
				return _FilmModeConfigCache;
			}
			_FilmModeConfigInited = true;
			_FilmModeConfigCache = IPlotFilmModeConfig.Create(Instance.FilmModeConfig);
			return _FilmModeConfigCache;
		}
	}

	public virtual EOverrideAudioLevel? OverrideAudioLevel
	{
		get
		{
			if ((Instance.NullMask & 0x400) == 0)
			{
				return null;
			}
			return (EOverrideAudioLevel)Instance.OverrideAudioLevel;
		}
	}

	public virtual bool? Mp4Mode
	{
		get
		{
			if ((Instance.NullMask & 0x800) == 0)
			{
				return null;
			}
			return Instance.Mp4Mode;
		}
	}

	public virtual IEntityControlConfig? EntityControlConfig
	{
		get
		{
			if (_EntityControlConfigInited)
			{
				return _EntityControlConfigCache;
			}
			_EntityControlConfigInited = true;
			_EntityControlConfigCache = IEntityControlConfig.Create(Instance.EntityControlConfig);
			return _EntityControlConfigCache;
		}
	}

	public virtual IVisualNovelConfig? VisualNovelConfig
	{
		get
		{
			if (_VisualNovelConfigInited)
			{
				return _VisualNovelConfigCache;
			}
			_VisualNovelConfigInited = true;
			_VisualNovelConfigCache = IVisualNovelConfig.Create(Instance.VisualNovelConfig);
			return _VisualNovelConfigCache;
		}
	}

	public virtual IPlotModeUiStyleLevelD? UiStyle
	{
		get
		{
			if (_UiStyleInited)
			{
				return _UiStyleCache;
			}
			_UiStyleInited = true;
			_UiStyleCache = IPlotModeUiStyleLevelD.Create(Instance.UiStyle);
			return _UiStyleCache;
		}
	}

	public virtual IPlotAudioConfig? AudioConfig
	{
		get
		{
			if (_AudioConfigInited)
			{
				return _AudioConfigCache;
			}
			_AudioConfigInited = true;
			_AudioConfigCache = IPlotAudioConfig.Create(Instance.AudioConfig);
			return _AudioConfigCache;
		}
	}

	public virtual IPlotRenderConfig? RenderConfig
	{
		get
		{
			if (_RenderConfigInited)
			{
				return _RenderConfigCache;
			}
			_RenderConfigInited = true;
			_RenderConfigCache = IPlotRenderConfig.Create(Instance.RenderConfig);
			return _RenderConfigCache;
		}
	}

	public static SetPlotMode Create(ISetPlotMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetPlotMode
		{
			Instance = instance.Value
		};
	}
}
