using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetFocusConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetFocusConfig Instance;

	private IBaseCurve? _FadeInCurveCache;

	private bool _FadeInCurveInited;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual IBaseCurve FadeInCurve
	{
		get
		{
			if (_FadeInCurveInited)
			{
				return _FadeInCurveCache;
			}
			_FadeInCurveInited = true;
			_FadeInCurveCache = IBaseCurve.Create(Instance.FadeInCurve);
			return _FadeInCurveCache;
		}
	}

	public static IResetFocusConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetFocusConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetFocusConfig
		{
			Instance = instance.Value
		};
	}
}
