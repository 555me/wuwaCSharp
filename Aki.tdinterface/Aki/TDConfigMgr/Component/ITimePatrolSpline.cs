using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimePatrolSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.ITimePatrolSpline? FbInstance;

	protected new ITimePatrolSpline_SetValue? PocoInterface;

	private List<ITimePatrolSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ITimePatrolSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ITimePatrolSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<ITimePatrolSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(ITimePatrolSplinePoint.Create(points[i]));
					}
				}
			}
			else
			{
				_PointsCache = PocoInterface?.Points;
			}
			return _PointsCache;
		}
		set
		{
			GetOrCreatePoco().Points = value;
			_PointsInited = false;
		}
	}

	private ITimePatrolSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimePatrolSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimePatrolSpline_SetValue());
	}

	public static ITimePatrolSpline Create(Aki.TDConfigMgr.Component.Fb.ITimePatrolSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimePatrolSpline
		{
			FbInstance = instance
		};
	}

	public static ITimePatrolSpline CreateFromSetValue(ITimePatrolSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimePatrolSpline
		{
			PocoInterface = value
		};
	}

	public new ITimePatrolSpline_SetValue ToSetValue()
	{
		return new ITimePatrolSpline_SetValue
		{
			Type = Type,
			Points = Points
		};
	}
}
