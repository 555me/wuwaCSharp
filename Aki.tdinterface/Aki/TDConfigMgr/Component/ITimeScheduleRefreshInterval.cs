using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleRefreshInterval
{
	protected Aki.TDConfigMgr.Component.Fb.ITimeScheduleRefreshInterval? FbInstance;

	protected ITimeScheduleRefreshInterval_SetValue? PocoInterface;

	public virtual float MaxInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxInterval;
		}
		set
		{
			GetOrCreatePoco().MaxInterval = value;
		}
	}

	public virtual float MinInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinInterval;
		}
		set
		{
			GetOrCreatePoco().MinInterval = value;
		}
	}

	private ITimeScheduleRefreshInterval_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleRefreshInterval 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleRefreshInterval_SetValue());
	}

	public static ITimeScheduleRefreshInterval Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleRefreshInterval? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleRefreshInterval
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleRefreshInterval CreateFromSetValue(ITimeScheduleRefreshInterval_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleRefreshInterval
		{
			PocoInterface = value
		};
	}

	public ITimeScheduleRefreshInterval_SetValue ToSetValue()
	{
		return new ITimeScheduleRefreshInterval_SetValue
		{
			MaxInterval = MaxInterval,
			MinInterval = MinInterval
		};
	}
}
