using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcLiftStopExitTiming : IPasserbyNpcExitTimingBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcLiftStopExitTiming? FbInstance;

	protected new IPasserbyNpcLiftStopExitTiming_SetValue? PocoInterface;

	private IPasserbyNpcIntervalExit _IntervalExitCache;

	private bool _IntervalExitInited;

	public override EPasserbyNpcExitTimingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcExitTimingType.LiftStop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPasserbyNpcIntervalExit? IntervalExit
	{
		get
		{
			if (_IntervalExitInited)
			{
				return _IntervalExitCache;
			}
			_IntervalExitInited = true;
			if (FbInstance != null)
			{
				_IntervalExitCache = IPasserbyNpcIntervalExit.Create(FbInstance.IntervalExit);
			}
			else
			{
				_IntervalExitCache = PocoInterface?.IntervalExit;
			}
			return _IntervalExitCache;
		}
		set
		{
			GetOrCreatePoco().IntervalExit = value;
			_IntervalExitInited = false;
		}
	}

	private IPasserbyNpcLiftStopExitTiming_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcLiftStopExitTiming 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcLiftStopExitTiming_SetValue());
	}

	public static IPasserbyNpcLiftStopExitTiming Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcLiftStopExitTiming? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcLiftStopExitTiming
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcLiftStopExitTiming CreateFromSetValue(IPasserbyNpcLiftStopExitTiming_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcLiftStopExitTiming
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcLiftStopExitTiming_SetValue ToSetValue()
	{
		return new IPasserbyNpcLiftStopExitTiming_SetValue
		{
			Type = Type,
			IntervalExit = IntervalExit
		};
	}
}
