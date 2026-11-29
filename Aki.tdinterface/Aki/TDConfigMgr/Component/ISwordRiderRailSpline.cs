using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISwordRiderRailSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISwordRiderRailSpline? FbInstance;

	protected new ISwordRiderRailSpline_SetValue? PocoInterface;

	private List<ISwordRiderRailSplinePoint> _PointsCache;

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

	public virtual ESwordRiderRailWall WallType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WallType;
			}
			if (PocoInterface == null)
			{
				return ESwordRiderRailWall.Inner;
			}
			return PocoInterface.WallType;
		}
		set
		{
			GetOrCreatePoco().WallType = value;
		}
	}

	public virtual string? PathEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PathEffect;
			}
			return PocoInterface?.PathEffect;
		}
		set
		{
			GetOrCreatePoco().PathEffect = value;
		}
	}

	public virtual List<ISwordRiderRailSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.ISwordRiderRailSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<ISwordRiderRailSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(ISwordRiderRailSplinePoint.Create(points[i]));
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

	private ISwordRiderRailSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwordRiderRailSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwordRiderRailSpline_SetValue());
	}

	public static ISwordRiderRailSpline Create(Aki.TDConfigMgr.Component.Fb.ISwordRiderRailSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwordRiderRailSpline
		{
			FbInstance = instance
		};
	}

	public static ISwordRiderRailSpline CreateFromSetValue(ISwordRiderRailSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwordRiderRailSpline
		{
			PocoInterface = value
		};
	}

	public new ISwordRiderRailSpline_SetValue ToSetValue()
	{
		return new ISwordRiderRailSpline_SetValue
		{
			Type = Type,
			WallType = WallType,
			PathEffect = PathEffect,
			Points = Points
		};
	}
}
