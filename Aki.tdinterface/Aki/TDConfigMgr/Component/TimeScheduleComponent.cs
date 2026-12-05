using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TimeScheduleComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TimeScheduleComponent? FbInstance;

	protected new TimeScheduleComponent_SetValue? PocoInterface;

	private List<ITimeScheduleConfig> _TimeScheduleConfigsCache;

	private bool _TimeScheduleConfigsInited;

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

	public virtual List<ITimeScheduleConfig> TimeScheduleConfigs
	{
		get
		{
			if (_TimeScheduleConfigsInited)
			{
				return _TimeScheduleConfigsCache;
			}
			_TimeScheduleConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ITimeScheduleConfig> timeScheduleConfigs = FbInstance.TimeScheduleConfigs;
				if (timeScheduleConfigs != null)
				{
					_TimeScheduleConfigsCache = new List<ITimeScheduleConfig>(timeScheduleConfigs.Count);
					for (int i = 0; i < timeScheduleConfigs.Count; i++)
					{
						_TimeScheduleConfigsCache.Add(ITimeScheduleConfig.Create(timeScheduleConfigs[i]));
					}
				}
			}
			else
			{
				_TimeScheduleConfigsCache = PocoInterface?.TimeScheduleConfigs;
			}
			return _TimeScheduleConfigsCache;
		}
		set
		{
			GetOrCreatePoco().TimeScheduleConfigs = value;
			_TimeScheduleConfigsInited = false;
		}
	}

	private TimeScheduleComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TimeScheduleComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TimeScheduleComponent_SetValue());
	}

	public static TimeScheduleComponent Create(Aki.TDConfigMgr.Component.Fb.TimeScheduleComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TimeScheduleComponent
		{
			FbInstance = instance
		};
	}

	public static TimeScheduleComponent CreateFromSetValue(TimeScheduleComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TimeScheduleComponent
		{
			PocoInterface = value
		};
	}

	public new TimeScheduleComponent_SetValue ToSetValue()
	{
		return new TimeScheduleComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TimeScheduleConfigs = TimeScheduleConfigs
		};
	}
}
