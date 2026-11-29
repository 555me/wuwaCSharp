using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityTrackControl : ITimelineTrackControlData
{
	protected new Aki.TDConfigMgr.Component.Fb.IEntityTrackControl? FbInstance;

	protected new IEntityTrackControl_SetValue? PocoInterface;

	private List<IEntityTrackControlPoint> _ControlPointsCache;

	private bool _ControlPointsInited;

	public override ETrackControlMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrackControlMode.Sequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual List<IEntityTrackControlPoint> ControlPoints
	{
		get
		{
			if (_ControlPointsInited)
			{
				return _ControlPointsCache;
			}
			_ControlPointsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityTrackControlPoint> controlPoints = FbInstance.ControlPoints;
				if (controlPoints != null)
				{
					_ControlPointsCache = new List<IEntityTrackControlPoint>(controlPoints.Count);
					for (int i = 0; i < controlPoints.Count; i++)
					{
						_ControlPointsCache.Add(IEntityTrackControlPoint.Create(controlPoints[i]));
					}
				}
			}
			else
			{
				_ControlPointsCache = PocoInterface?.ControlPoints;
			}
			return _ControlPointsCache;
		}
		set
		{
			GetOrCreatePoco().ControlPoints = value;
			_ControlPointsInited = false;
		}
	}

	private IEntityTrackControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityTrackControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityTrackControl_SetValue());
	}

	public static IEntityTrackControl Create(Aki.TDConfigMgr.Component.Fb.IEntityTrackControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityTrackControl
		{
			FbInstance = instance
		};
	}

	public static IEntityTrackControl CreateFromSetValue(IEntityTrackControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityTrackControl
		{
			PocoInterface = value
		};
	}

	public new IEntityTrackControl_SetValue ToSetValue()
	{
		return new IEntityTrackControl_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			ControlPoints = ControlPoints
		};
	}
}
