using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TimelineTrackControlComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TimelineTrackControlComponent? FbInstance;

	protected new TimelineTrackControlComponent_SetValue? PocoInterface;

	private List<ITimelineControlGroup> _ControlGroupsCache;

	private bool _ControlGroupsInited;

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

	public virtual List<ITimelineControlGroup> ControlGroups
	{
		get
		{
			if (_ControlGroupsInited)
			{
				return _ControlGroupsCache;
			}
			_ControlGroupsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ITimelineControlGroup> controlGroups = FbInstance.ControlGroups;
				if (controlGroups != null)
				{
					_ControlGroupsCache = new List<ITimelineControlGroup>(controlGroups.Count);
					for (int i = 0; i < controlGroups.Count; i++)
					{
						_ControlGroupsCache.Add(ITimelineControlGroup.Create(controlGroups[i]));
					}
				}
			}
			else
			{
				_ControlGroupsCache = PocoInterface?.ControlGroups;
			}
			return _ControlGroupsCache;
		}
		set
		{
			GetOrCreatePoco().ControlGroups = value;
			_ControlGroupsInited = false;
		}
	}

	private TimelineTrackControlComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TimelineTrackControlComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TimelineTrackControlComponent_SetValue());
	}

	public static TimelineTrackControlComponent Create(Aki.TDConfigMgr.Component.Fb.TimelineTrackControlComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TimelineTrackControlComponent
		{
			FbInstance = instance
		};
	}

	public static TimelineTrackControlComponent CreateFromSetValue(TimelineTrackControlComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TimelineTrackControlComponent
		{
			PocoInterface = value
		};
	}

	public new TimelineTrackControlComponent_SetValue ToSetValue()
	{
		return new TimelineTrackControlComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ControlGroups = ControlGroups
		};
	}
}
