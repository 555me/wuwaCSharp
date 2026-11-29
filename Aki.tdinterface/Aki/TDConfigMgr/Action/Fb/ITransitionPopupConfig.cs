using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITransitionPopupConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupConfig Instance;

	private Aki.TDConfigMgr.Action.ITransitionPopupStyle _PopupStyleCache;

	private bool _PopupStyleInited;

	public virtual float? Duration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ITransitionPopupStyle PopupStyle
	{
		get
		{
			if (_PopupStyleInited)
			{
				return _PopupStyleCache;
			}
			_PopupStyleInited = true;
			_PopupStyleCache = ActionReadHelper.ReadITransitionPopupConfig_PopupStyle(Instance);
			return _PopupStyleCache;
		}
	}

	public static ITransitionPopupConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransitionPopupConfig
		{
			Instance = instance.Value
		};
	}
}
