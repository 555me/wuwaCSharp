using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetPlotMode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetPlotMode? FbInstance;

	protected SetPlotMode_SetValue? PocoInterface;

	private FadeInScreen _FastFadeInCache;

	private bool _FastFadeInInited;

	private IPhoneMessageConfig _PhoneMessageConfigCache;

	private bool _PhoneMessageConfigInited;

	private IPlotFilmModeConfig _FilmModeConfigCache;

	private bool _FilmModeConfigInited;

	private IEntityControlConfig _EntityControlConfigCache;

	private bool _EntityControlConfigInited;

	private IVisualNovelConfig _VisualNovelConfigCache;

	private bool _VisualNovelConfigInited;

	private IPlotModeUiStyleLevelD _UiStyleCache;

	private bool _UiStyleInited;

	private IPlotAudioConfig _AudioConfigCache;

	private bool _AudioConfigInited;

	private IPlotRenderConfig _RenderConfigCache;

	private bool _RenderConfigInited;

	public virtual string Mode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mode;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mode;
		}
		set
		{
			GetOrCreatePoco().Mode = value;
		}
	}

	public virtual bool? IsSwitchMainRole
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSwitchMainRole;
			}
			return PocoInterface?.IsSwitchMainRole;
		}
		set
		{
			GetOrCreatePoco().IsSwitchMainRole = value;
		}
	}

	public virtual bool? UseFlowCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseFlowCamera;
			}
			return PocoInterface?.UseFlowCamera;
		}
		set
		{
			GetOrCreatePoco().UseFlowCamera = value;
		}
	}

	public virtual bool? Interruptible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Interruptible;
			}
			return PocoInterface?.Interruptible;
		}
		set
		{
			GetOrCreatePoco().Interruptible = value;
		}
	}

	public virtual bool? NoSkip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NoSkip;
			}
			return PocoInterface?.NoSkip;
		}
		set
		{
			GetOrCreatePoco().NoSkip = value;
		}
	}

	public virtual bool? DisableAutoFadeOut
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableAutoFadeOut;
			}
			return PocoInterface?.DisableAutoFadeOut;
		}
		set
		{
			GetOrCreatePoco().DisableAutoFadeOut = value;
		}
	}

	public virtual bool? WaitForPlayerMotionEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WaitForPlayerMotionEnd;
			}
			return PocoInterface?.WaitForPlayerMotionEnd;
		}
		set
		{
			GetOrCreatePoco().WaitForPlayerMotionEnd = value;
		}
	}

	public virtual bool? NoUiEnterAnimation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NoUiEnterAnimation;
			}
			return PocoInterface?.NoUiEnterAnimation;
		}
		set
		{
			GetOrCreatePoco().NoUiEnterAnimation = value;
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
			if (FbInstance != null)
			{
				_FastFadeInCache = FadeInScreen.Create(FbInstance.FastFadeIn);
			}
			else
			{
				_FastFadeInCache = PocoInterface?.FastFadeIn;
			}
			return _FastFadeInCache;
		}
		set
		{
			GetOrCreatePoco().FastFadeIn = value;
			_FastFadeInInited = false;
		}
	}

	public virtual bool? KeepMainRolePose
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepMainRolePose;
			}
			return PocoInterface?.KeepMainRolePose;
		}
		set
		{
			GetOrCreatePoco().KeepMainRolePose = value;
		}
	}

	public virtual IPromptStyleBase? PromptStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PromptStyle;
			}
			return PocoInterface?.PromptStyle;
		}
		set
		{
			GetOrCreatePoco().PromptStyle = value;
		}
	}

	public virtual ISubtitleStyleBase? SubtitleStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubtitleStyle;
			}
			return PocoInterface?.SubtitleStyle;
		}
		set
		{
			GetOrCreatePoco().SubtitleStyle = value;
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
			if (FbInstance != null)
			{
				_PhoneMessageConfigCache = IPhoneMessageConfig.Create(FbInstance.PhoneMessageConfig);
			}
			else
			{
				_PhoneMessageConfigCache = PocoInterface?.PhoneMessageConfig;
			}
			return _PhoneMessageConfigCache;
		}
		set
		{
			GetOrCreatePoco().PhoneMessageConfig = value;
			_PhoneMessageConfigInited = false;
		}
	}

	public virtual int? SystemGameDialogConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SystemGameDialogConfigId;
			}
			return PocoInterface?.SystemGameDialogConfigId;
		}
		set
		{
			GetOrCreatePoco().SystemGameDialogConfigId = value;
		}
	}

	public virtual EMainCharacterSkin? MainCharacterSkin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MainCharacterSkin;
			}
			return PocoInterface?.MainCharacterSkin;
		}
		set
		{
			GetOrCreatePoco().MainCharacterSkin = value;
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
			if (FbInstance != null)
			{
				_FilmModeConfigCache = IPlotFilmModeConfig.Create(FbInstance.FilmModeConfig);
			}
			else
			{
				_FilmModeConfigCache = PocoInterface?.FilmModeConfig;
			}
			return _FilmModeConfigCache;
		}
		set
		{
			GetOrCreatePoco().FilmModeConfig = value;
			_FilmModeConfigInited = false;
		}
	}

	public virtual EOverrideAudioLevel? OverrideAudioLevel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverrideAudioLevel;
			}
			return PocoInterface?.OverrideAudioLevel;
		}
		set
		{
			GetOrCreatePoco().OverrideAudioLevel = value;
		}
	}

	public virtual bool? Mp4Mode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mp4Mode;
			}
			return PocoInterface?.Mp4Mode;
		}
		set
		{
			GetOrCreatePoco().Mp4Mode = value;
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
			if (FbInstance != null)
			{
				_EntityControlConfigCache = IEntityControlConfig.Create(FbInstance.EntityControlConfig);
			}
			else
			{
				_EntityControlConfigCache = PocoInterface?.EntityControlConfig;
			}
			return _EntityControlConfigCache;
		}
		set
		{
			GetOrCreatePoco().EntityControlConfig = value;
			_EntityControlConfigInited = false;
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
			if (FbInstance != null)
			{
				_VisualNovelConfigCache = IVisualNovelConfig.Create(FbInstance.VisualNovelConfig);
			}
			else
			{
				_VisualNovelConfigCache = PocoInterface?.VisualNovelConfig;
			}
			return _VisualNovelConfigCache;
		}
		set
		{
			GetOrCreatePoco().VisualNovelConfig = value;
			_VisualNovelConfigInited = false;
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
			if (FbInstance != null)
			{
				_UiStyleCache = IPlotModeUiStyleLevelD.Create(FbInstance.UiStyle);
			}
			else
			{
				_UiStyleCache = PocoInterface?.UiStyle;
			}
			return _UiStyleCache;
		}
		set
		{
			GetOrCreatePoco().UiStyle = value;
			_UiStyleInited = false;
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
			if (FbInstance != null)
			{
				_AudioConfigCache = IPlotAudioConfig.Create(FbInstance.AudioConfig);
			}
			else
			{
				_AudioConfigCache = PocoInterface?.AudioConfig;
			}
			return _AudioConfigCache;
		}
		set
		{
			GetOrCreatePoco().AudioConfig = value;
			_AudioConfigInited = false;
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
			if (FbInstance != null)
			{
				_RenderConfigCache = IPlotRenderConfig.Create(FbInstance.RenderConfig);
			}
			else
			{
				_RenderConfigCache = PocoInterface?.RenderConfig;
			}
			return _RenderConfigCache;
		}
		set
		{
			GetOrCreatePoco().RenderConfig = value;
			_RenderConfigInited = false;
		}
	}

	private SetPlotMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new SetPlotMode_SetValue());
	}

	public static SetPlotMode Create(Aki.TDConfigMgr.Action.Fb.SetPlotMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetPlotMode
		{
			FbInstance = instance
		};
	}

	public static SetPlotMode CreateFromSetValue(SetPlotMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetPlotMode
		{
			PocoInterface = value
		};
	}

	public SetPlotMode_SetValue ToSetValue()
	{
		return new SetPlotMode_SetValue
		{
			Mode = Mode,
			IsSwitchMainRole = IsSwitchMainRole,
			UseFlowCamera = UseFlowCamera,
			Interruptible = Interruptible,
			NoSkip = NoSkip,
			DisableAutoFadeOut = DisableAutoFadeOut,
			WaitForPlayerMotionEnd = WaitForPlayerMotionEnd,
			NoUiEnterAnimation = NoUiEnterAnimation,
			FastFadeIn = FastFadeIn,
			KeepMainRolePose = KeepMainRolePose,
			PromptStyle = PromptStyle,
			SubtitleStyle = SubtitleStyle,
			PhoneMessageConfig = PhoneMessageConfig,
			SystemGameDialogConfigId = SystemGameDialogConfigId,
			MainCharacterSkin = MainCharacterSkin,
			FilmModeConfig = FilmModeConfig,
			OverrideAudioLevel = OverrideAudioLevel,
			Mp4Mode = Mp4Mode,
			EntityControlConfig = EntityControlConfig,
			VisualNovelConfig = VisualNovelConfig,
			UiStyle = UiStyle,
			AudioConfig = AudioConfig,
			RenderConfig = RenderConfig
		};
	}
}
