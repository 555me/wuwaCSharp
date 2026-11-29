using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleLanguageOverride
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleLanguageOverride Instance;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitlePositionBase _PositionCache;

	private bool _PositionInited;

	public virtual string Language => Instance.Language;

	public virtual Aki.TDConfigMgr.Action.ISceneUiSubtitlePositionBase Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			_PositionCache = ActionReadHelper.ReadISceneUiSubtitleLanguageOverride_Position(Instance);
			return _PositionCache;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Scale;
		}
	}

	public static ISceneUiSubtitleLanguageOverride Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleLanguageOverride? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleLanguageOverride
		{
			Instance = instance.Value
		};
	}
}
