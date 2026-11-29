using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISequenceTrackControl : ITimelineTrackControlData
{
	protected new Aki.TDConfigMgr.Component.Fb.ISequenceTrackControl? FbInstance;

	protected new ISequenceTrackControl_SetValue? PocoInterface;

	private List<ISequenceTrackControlPoint> _ControlPointsCache;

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

	public virtual string Sequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Sequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Sequence;
		}
		set
		{
			GetOrCreatePoco().Sequence = value;
		}
	}

	public virtual List<ISequenceTrackControlPoint> ControlPoints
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
				List<Aki.TDConfigMgr.Component.Fb.ISequenceTrackControlPoint> controlPoints = FbInstance.ControlPoints;
				if (controlPoints != null)
				{
					_ControlPointsCache = new List<ISequenceTrackControlPoint>(controlPoints.Count);
					for (int i = 0; i < controlPoints.Count; i++)
					{
						_ControlPointsCache.Add(ISequenceTrackControlPoint.Create(controlPoints[i]));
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

	private ISequenceTrackControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISequenceTrackControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISequenceTrackControl_SetValue());
	}

	public static ISequenceTrackControl Create(Aki.TDConfigMgr.Component.Fb.ISequenceTrackControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISequenceTrackControl
		{
			FbInstance = instance
		};
	}

	public static ISequenceTrackControl CreateFromSetValue(ISequenceTrackControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISequenceTrackControl
		{
			PocoInterface = value
		};
	}

	public new ISequenceTrackControl_SetValue ToSetValue()
	{
		return new ISequenceTrackControl_SetValue
		{
			Type = Type,
			Sequence = Sequence,
			ControlPoints = ControlPoints
		};
	}
}
