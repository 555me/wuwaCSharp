using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraTransitionFromCurrent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraTransitionFromCurrent Instance;

	private ICameraParams? _TargetCache;

	private bool _TargetInited;

	public virtual ICameraParams Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ICameraParams.Create(Instance.Target);
			return _TargetCache;
		}
	}

	public virtual float Duration => Instance.Duration;

	public static ICameraTransitionFromCurrent Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraTransitionFromCurrent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraTransitionFromCurrent
		{
			Instance = instance.Value
		};
	}
}
