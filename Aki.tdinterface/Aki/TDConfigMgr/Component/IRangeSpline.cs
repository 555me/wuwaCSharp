using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRangeSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IRangeSpline? FbInstance;

	protected new IRangeSpline_SetValue? PocoInterface;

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

	public virtual float Height
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Height;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Height;
		}
		set
		{
			GetOrCreatePoco().Height = value;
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

	private IRangeSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRangeSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRangeSpline_SetValue());
	}

	public static IRangeSpline Create(Aki.TDConfigMgr.Component.Fb.IRangeSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRangeSpline
		{
			FbInstance = instance
		};
	}

	public static IRangeSpline CreateFromSetValue(IRangeSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRangeSpline
		{
			PocoInterface = value
		};
	}

	public new IRangeSpline_SetValue ToSetValue()
	{
		return new IRangeSpline_SetValue
		{
			Type = Type,
			Height = Height,
			Points = Points
		};
	}
}
