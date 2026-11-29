using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TimelineTrackControlComponent : IComponentBase
{
	private ITimelineTrackControlComponent Instance;

	private List<ITimelineControlGroup> _ControlGroupsCache;

	private bool _ControlGroupsInited;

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

	public virtual List<ITimelineControlGroup> ControlGroups
	{
		get
		{
			if (_ControlGroupsInited)
			{
				return _ControlGroupsCache;
			}
			_ControlGroupsInited = true;
			int controlGroupsLength = Instance.ControlGroupsLength;
			_ControlGroupsCache = new List<ITimelineControlGroup>(controlGroupsLength);
			for (int i = 0; i < controlGroupsLength; i++)
			{
				_ControlGroupsCache.Add(ITimelineControlGroup.Create(Instance.ControlGroups(i)));
			}
			return _ControlGroupsCache;
		}
	}

	public static TimelineTrackControlComponent Create(ITimelineTrackControlComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TimelineTrackControlComponent
		{
			Instance = instance.Value
		};
	}
}
