using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPetalGrabRoleMotionInteract : IRoleMotionInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPetalGrabRoleMotionInteract Instance;

	private Aki.TDConfigMgr.Action.Fb.PosAndRot? _GrabPointOffsetCache;

	private bool _GrabPointOffsetInited;

	private List<IPetalGrabEvent>? _GrabEventsCache;

	private bool _GrabEventsInited;

	private Aki.TDConfigMgr.Action.ISplineMovePattern _FlightSplineMovePatternCache;

	private bool _FlightSplineMovePatternInited;

	public override ERoleMotionInteractType Type => (ERoleMotionInteractType)Instance.Type;

	public virtual EPetalGrabHandType HandOption => (EPetalGrabHandType)Instance.HandOption;

	public virtual Aki.TDConfigMgr.Action.Fb.PosAndRot? GrabPointOffset
	{
		get
		{
			if (_GrabPointOffsetInited)
			{
				return _GrabPointOffsetCache;
			}
			_GrabPointOffsetInited = true;
			_GrabPointOffsetCache = Aki.TDConfigMgr.Action.Fb.PosAndRot.Create(Instance.GrabPointOffset);
			return _GrabPointOffsetCache;
		}
	}

	public virtual List<IPetalGrabEvent>? GrabEvents
	{
		get
		{
			if (_GrabEventsInited)
			{
				return _GrabEventsCache;
			}
			_GrabEventsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int grabEventsLength = Instance.GrabEventsLength;
			_GrabEventsCache = new List<IPetalGrabEvent>(grabEventsLength);
			for (int i = 0; i < grabEventsLength; i++)
			{
				_GrabEventsCache.Add(IPetalGrabEvent.Create(Instance.GrabEvents(i)));
			}
			return _GrabEventsCache;
		}
	}

	public virtual int? NextPointEntityId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.NextPointEntityId;
		}
	}

	public virtual int? FlightSplineId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.FlightSplineId;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ISplineMovePattern FlightSplineMovePattern
	{
		get
		{
			if (_FlightSplineMovePatternInited)
			{
				return _FlightSplineMovePatternCache;
			}
			_FlightSplineMovePatternInited = true;
			_FlightSplineMovePatternCache = ComponentReadHelper.ReadIPetalGrabRoleMotionInteract_FlightSplineMovePattern(Instance);
			return _FlightSplineMovePatternCache;
		}
	}

	public static IPetalGrabRoleMotionInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IPetalGrabRoleMotionInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPetalGrabRoleMotionInteract
		{
			Instance = instance.Value
		};
	}
}
