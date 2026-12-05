using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleConfig Instance;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitlePositionBase _PositionCache;

	private bool _PositionInited;

	private ISceneUiSubtitleLocalizationConfig? _LocalizationConfigCache;

	private bool _LocalizationConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISceneUiSubtitlePositionBase Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			_PositionCache = ActionReadHelper.ReadISceneUiSubtitleConfig_Position(Instance);
			return _PositionCache;
		}
	}

	public virtual bool? LockFacingCamera
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.LockFacingCamera;
		}
	}

	public virtual bool? IsOccluded
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsOccluded;
		}
	}

	public virtual ISceneUiSubtitleLocalizationConfig? LocalizationConfig
	{
		get
		{
			if (_LocalizationConfigInited)
			{
				return _LocalizationConfigCache;
			}
			_LocalizationConfigInited = true;
			_LocalizationConfigCache = ISceneUiSubtitleLocalizationConfig.Create(Instance.LocalizationConfig);
			return _LocalizationConfigCache;
		}
	}

	public static ISceneUiSubtitleConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleConfig
		{
			Instance = instance.Value
		};
	}
}
