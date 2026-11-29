using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TimeStopComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TimeStopComponent? FbInstance;

	protected new TimeStopComponent_SetValue? PocoInterface;

	private ITimeStopTarget _TargetCache;

	private bool _TargetInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual string ActiveState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActiveState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActiveState;
		}
		set
		{
			GetOrCreatePoco().ActiveState = value;
		}
	}

	public virtual int StopTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StopTime;
		}
		set
		{
			GetOrCreatePoco().StopTime = value;
		}
	}

	public virtual ITimeStopTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			if (FbInstance != null)
			{
				_TargetCache = ITimeStopTarget.Create(FbInstance.Target);
			}
			else
			{
				_TargetCache = PocoInterface?.Target;
			}
			return _TargetCache;
		}
		set
		{
			GetOrCreatePoco().Target = value;
			_TargetInited = false;
		}
	}

	private TimeStopComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TimeStopComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TimeStopComponent_SetValue());
	}

	public static TimeStopComponent Create(Aki.TDConfigMgr.Component.Fb.TimeStopComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TimeStopComponent
		{
			FbInstance = instance
		};
	}

	public static TimeStopComponent CreateFromSetValue(TimeStopComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TimeStopComponent
		{
			PocoInterface = value
		};
	}

	public new TimeStopComponent_SetValue ToSetValue()
	{
		return new TimeStopComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ActiveState = ActiveState,
			StopTime = StopTime,
			Target = Target
		};
	}
}
