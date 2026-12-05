using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcIntervalExit
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcIntervalExit Instance;

	private IPasserbyNpcPerNpcRandomExitInterval? _IntervalTypeCache;

	private bool _IntervalTypeInited;

	public virtual IPasserbyNpcPerNpcRandomExitInterval IntervalType
	{
		get
		{
			if (_IntervalTypeInited)
			{
				return _IntervalTypeCache;
			}
			_IntervalTypeInited = true;
			_IntervalTypeCache = IPasserbyNpcPerNpcRandomExitInterval.Create(Instance.IntervalType);
			return _IntervalTypeCache;
		}
	}

	public static IPasserbyNpcIntervalExit Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcIntervalExit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcIntervalExit
		{
			Instance = instance.Value
		};
	}
}
