using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleScatter : ISceneUiSubtitleStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleScatter Instance;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitlePositionBase _PositionCache;

	private bool _PositionInited;

	private ISceneUiSubtitleLocalizationConfig? _LocalizationConfigCache;

	private bool _LocalizationConfigInited;

	public override Aki.TDConfigMgr.Action.ISceneUiSubtitlePositionBase Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			_PositionCache = ActionReadHelper.ReadISceneUiSubtitleScatter_Position(Instance);
			return _PositionCache;
		}
	}

	public override bool? LockFacingCamera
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

	public override bool? IsOccluded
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

	public override ISceneUiSubtitleLocalizationConfig? LocalizationConfig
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

	public override ESceneUiSubtitleStyleType Type => (ESceneUiSubtitleStyleType)Instance.Type;

	public static ISceneUiSubtitleScatter Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleScatter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleScatter
		{
			Instance = instance.Value
		};
	}
}
