using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IButterflySpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IButterflySpline? FbInstance;

	protected new IButterflySpline_SetValue? PocoInterface;

	private List<IButterflySplinePoint> _PointsCache;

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

	public virtual List<IButterflySplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.IButterflySplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<IButterflySplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(IButterflySplinePoint.Create(points[i]));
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

	private IButterflySpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IButterflySpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IButterflySpline_SetValue());
	}

	public static IButterflySpline Create(Aki.TDConfigMgr.Component.Fb.IButterflySpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IButterflySpline
		{
			FbInstance = instance
		};
	}

	public static IButterflySpline CreateFromSetValue(IButterflySpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IButterflySpline
		{
			PocoInterface = value
		};
	}

	public new IButterflySpline_SetValue ToSetValue()
	{
		return new IButterflySpline_SetValue
		{
			Type = Type,
			Points = Points
		};
	}
}
