using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPetalGrabRoleMotionInteract : IRoleMotionInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPetalGrabRoleMotionInteract? FbInstance;

	protected new IPetalGrabRoleMotionInteract_SetValue? PocoInterface;

	private PosAndRot _GrabPointOffsetCache;

	private bool _GrabPointOffsetInited;

	private List<IPetalGrabEvent>? _GrabEventsCache;

	private bool _GrabEventsInited;

	public override ERoleMotionInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoleMotionInteractType.PetalGrab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EPetalGrabHandType HandOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandOption;
			}
			if (PocoInterface == null)
			{
				return EPetalGrabHandType.LeftHand;
			}
			return PocoInterface.HandOption;
		}
		set
		{
			GetOrCreatePoco().HandOption = value;
		}
	}

	public virtual PosAndRot? GrabPointOffset
	{
		get
		{
			if (_GrabPointOffsetInited)
			{
				return _GrabPointOffsetCache;
			}
			_GrabPointOffsetInited = true;
			if (FbInstance != null)
			{
				_GrabPointOffsetCache = PosAndRot.Create(FbInstance.GrabPointOffset);
			}
			else
			{
				_GrabPointOffsetCache = PocoInterface?.GrabPointOffset;
			}
			return _GrabPointOffsetCache;
		}
		set
		{
			GetOrCreatePoco().GrabPointOffset = value;
			_GrabPointOffsetInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPetalGrabEvent> grabEvents = FbInstance.GrabEvents;
				if (grabEvents != null)
				{
					_GrabEventsCache = new List<IPetalGrabEvent>(grabEvents.Count);
					for (int i = 0; i < grabEvents.Count; i++)
					{
						_GrabEventsCache.Add(IPetalGrabEvent.Create(grabEvents[i]));
					}
				}
			}
			else
			{
				_GrabEventsCache = PocoInterface?.GrabEvents;
			}
			return _GrabEventsCache;
		}
		set
		{
			GetOrCreatePoco().GrabEvents = value;
			_GrabEventsInited = false;
		}
	}

	public virtual int? NextPointEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NextPointEntityId;
			}
			return PocoInterface?.NextPointEntityId;
		}
		set
		{
			GetOrCreatePoco().NextPointEntityId = value;
		}
	}

	public virtual int? FlightSplineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlightSplineId;
			}
			return PocoInterface?.FlightSplineId;
		}
		set
		{
			GetOrCreatePoco().FlightSplineId = value;
		}
	}

	public virtual ISplineMovePattern? FlightSplineMovePattern
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlightSplineMovePattern;
			}
			return PocoInterface?.FlightSplineMovePattern;
		}
		set
		{
			GetOrCreatePoco().FlightSplineMovePattern = value;
		}
	}

	private IPetalGrabRoleMotionInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPetalGrabRoleMotionInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPetalGrabRoleMotionInteract_SetValue());
	}

	public static IPetalGrabRoleMotionInteract Create(Aki.TDConfigMgr.Component.Fb.IPetalGrabRoleMotionInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalGrabRoleMotionInteract
		{
			FbInstance = instance
		};
	}

	public static IPetalGrabRoleMotionInteract CreateFromSetValue(IPetalGrabRoleMotionInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalGrabRoleMotionInteract
		{
			PocoInterface = value
		};
	}

	public new IPetalGrabRoleMotionInteract_SetValue ToSetValue()
	{
		return new IPetalGrabRoleMotionInteract_SetValue
		{
			Type = Type,
			HandOption = HandOption,
			GrabPointOffset = GrabPointOffset,
			GrabEvents = GrabEvents,
			NextPointEntityId = NextPointEntityId,
			FlightSplineId = FlightSplineId,
			FlightSplineMovePattern = FlightSplineMovePattern
		};
	}
}
