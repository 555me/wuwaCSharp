using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TimeScheduleComponent : IComponentBase
{
	private ITimeScheduleComponent Instance;

	private List<ITimeScheduleConfig> _TimeScheduleConfigsCache;

	private bool _TimeScheduleConfigsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<ITimeScheduleConfig> TimeScheduleConfigs
	{
		get
		{
			if (_TimeScheduleConfigsInited)
			{
				return _TimeScheduleConfigsCache;
			}
			_TimeScheduleConfigsInited = true;
			int timeScheduleConfigsLength = Instance.TimeScheduleConfigsLength;
			_TimeScheduleConfigsCache = new List<ITimeScheduleConfig>(timeScheduleConfigsLength);
			for (int i = 0; i < timeScheduleConfigsLength; i++)
			{
				_TimeScheduleConfigsCache.Add(ITimeScheduleConfig.Create(Instance.TimeScheduleConfigs(i)));
			}
			return _TimeScheduleConfigsCache;
		}
	}

	public static TimeScheduleComponent Create(ITimeScheduleComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TimeScheduleComponent
		{
			Instance = instance.Value
		};
	}
}
