using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorSlideSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMotorSlideSpline? FbInstance;

	protected new IMotorSlideSpline_SetValue? PocoInterface;

	private List<IMotorSlideSplinePoint> _PointsCache;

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

	public virtual float RangeRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RangeRadius;
		}
		set
		{
			GetOrCreatePoco().RangeRadius = value;
		}
	}

	public virtual List<IMotorSlideSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.IMotorSlideSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<IMotorSlideSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(IMotorSlideSplinePoint.Create(points[i]));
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

	private IMotorSlideSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorSlideSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorSlideSpline_SetValue());
	}

	public static IMotorSlideSpline Create(Aki.TDConfigMgr.Component.Fb.IMotorSlideSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorSlideSpline
		{
			FbInstance = instance
		};
	}

	public static IMotorSlideSpline CreateFromSetValue(IMotorSlideSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorSlideSpline
		{
			PocoInterface = value
		};
	}

	public new IMotorSlideSpline_SetValue ToSetValue()
	{
		return new IMotorSlideSpline_SetValue
		{
			Type = Type,
			RangeRadius = RangeRadius,
			Points = Points
		};
	}
}
