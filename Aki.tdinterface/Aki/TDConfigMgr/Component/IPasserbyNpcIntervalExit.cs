using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcIntervalExit
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcIntervalExit? FbInstance;

	protected IPasserbyNpcIntervalExit_SetValue? PocoInterface;

	private IPasserbyNpcPerNpcRandomExitInterval _IntervalTypeCache;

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
			if (FbInstance != null)
			{
				_IntervalTypeCache = IPasserbyNpcPerNpcRandomExitInterval.Create(FbInstance.IntervalType);
			}
			else
			{
				_IntervalTypeCache = PocoInterface?.IntervalType;
			}
			return _IntervalTypeCache;
		}
		set
		{
			GetOrCreatePoco().IntervalType = value;
			_IntervalTypeInited = false;
		}
	}

	private IPasserbyNpcIntervalExit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcIntervalExit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcIntervalExit_SetValue());
	}

	public static IPasserbyNpcIntervalExit Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcIntervalExit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcIntervalExit
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcIntervalExit CreateFromSetValue(IPasserbyNpcIntervalExit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcIntervalExit
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcIntervalExit_SetValue ToSetValue()
	{
		return new IPasserbyNpcIntervalExit_SetValue
		{
			IntervalType = IntervalType
		};
	}
}
