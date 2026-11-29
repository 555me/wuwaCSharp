using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcLiftStopExitTiming : IPasserbyNpcExitTimingBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcLiftStopExitTiming Instance;

	private IPasserbyNpcIntervalExit? _IntervalExitCache;

	private bool _IntervalExitInited;

	public override EPasserbyNpcExitTimingType Type => (EPasserbyNpcExitTimingType)Instance.Type;

	public virtual IPasserbyNpcIntervalExit? IntervalExit
	{
		get
		{
			if (_IntervalExitInited)
			{
				return _IntervalExitCache;
			}
			_IntervalExitInited = true;
			_IntervalExitCache = IPasserbyNpcIntervalExit.Create(Instance.IntervalExit);
			return _IntervalExitCache;
		}
	}

	public static IPasserbyNpcLiftStopExitTiming Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcLiftStopExitTiming? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcLiftStopExitTiming
		{
			Instance = instance.Value
		};
	}
}
