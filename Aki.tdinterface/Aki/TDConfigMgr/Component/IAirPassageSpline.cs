using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirPassageSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IAirPassageSpline? FbInstance;

	protected new IAirPassageSpline_SetValue? PocoInterface;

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

	public virtual string MiddleLineEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiddleLineEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MiddleLineEffect;
		}
		set
		{
			GetOrCreatePoco().MiddleLineEffect = value;
		}
	}

	public virtual string TailCircleEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TailCircleEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TailCircleEffect;
		}
		set
		{
			GetOrCreatePoco().TailCircleEffect = value;
		}
	}

	public virtual string MiddleCircleEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiddleCircleEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MiddleCircleEffect;
		}
		set
		{
			GetOrCreatePoco().MiddleCircleEffect = value;
		}
	}

	public virtual string MiddleCircleOverlyingEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiddleCircleOverlyingEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MiddleCircleOverlyingEffect;
		}
		set
		{
			GetOrCreatePoco().MiddleCircleOverlyingEffect = value;
		}
	}

	public virtual float MiddleCircleSpace
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiddleCircleSpace;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MiddleCircleSpace;
		}
		set
		{
			GetOrCreatePoco().MiddleCircleSpace = value;
		}
	}

	public virtual float MiddleCircleRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiddleCircleRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MiddleCircleRadius;
		}
		set
		{
			GetOrCreatePoco().MiddleCircleRadius = value;
		}
	}

	public virtual float MovableRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MovableRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MovableRadius;
		}
		set
		{
			GetOrCreatePoco().MovableRadius = value;
		}
	}

	public virtual float Resistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Resistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Resistance;
		}
		set
		{
			GetOrCreatePoco().Resistance = value;
		}
	}

	public virtual float SpeedLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.SpeedLimit;
		}
		set
		{
			GetOrCreatePoco().SpeedLimit = value;
		}
	}

	public virtual float SprintSpeedLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SprintSpeedLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.SprintSpeedLimit;
		}
		set
		{
			GetOrCreatePoco().SprintSpeedLimit = value;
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

	private IAirPassageSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirPassageSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirPassageSpline_SetValue());
	}

	public static IAirPassageSpline Create(Aki.TDConfigMgr.Component.Fb.IAirPassageSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirPassageSpline
		{
			FbInstance = instance
		};
	}

	public static IAirPassageSpline CreateFromSetValue(IAirPassageSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirPassageSpline
		{
			PocoInterface = value
		};
	}

	public new IAirPassageSpline_SetValue ToSetValue()
	{
		return new IAirPassageSpline_SetValue
		{
			Type = Type,
			MiddleLineEffect = MiddleLineEffect,
			TailCircleEffect = TailCircleEffect,
			MiddleCircleEffect = MiddleCircleEffect,
			MiddleCircleOverlyingEffect = MiddleCircleOverlyingEffect,
			MiddleCircleSpace = MiddleCircleSpace,
			MiddleCircleRadius = MiddleCircleRadius,
			MovableRadius = MovableRadius,
			Resistance = Resistance,
			SpeedLimit = SpeedLimit,
			SprintSpeedLimit = SprintSpeedLimit,
			Points = Points
		};
	}
}
