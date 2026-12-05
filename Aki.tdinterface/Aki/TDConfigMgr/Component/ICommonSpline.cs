using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICommonSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.ICommonSpline? FbInstance;

	protected new ICommonSpline_SetValue? PocoInterface;

	private List<ICommonSplinePoint> _PointsCache;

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

	public virtual List<ICommonSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.ICommonSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<ICommonSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(ICommonSplinePoint.Create(points[i]));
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

	private ICommonSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonSpline_SetValue());
	}

	public static ICommonSpline Create(Aki.TDConfigMgr.Component.Fb.ICommonSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonSpline
		{
			FbInstance = instance
		};
	}

	public static ICommonSpline CreateFromSetValue(ICommonSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonSpline
		{
			PocoInterface = value
		};
	}

	public new ICommonSpline_SetValue ToSetValue()
	{
		return new ICommonSpline_SetValue
		{
			Type = Type,
			Points = Points
		};
	}
}
