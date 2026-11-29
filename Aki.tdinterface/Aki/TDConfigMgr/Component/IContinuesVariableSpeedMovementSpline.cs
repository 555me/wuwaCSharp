using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IContinuesVariableSpeedMovementSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IContinuesVariableSpeedMovementSpline? FbInstance;

	protected new IContinuesVariableSpeedMovementSpline_SetValue? PocoInterface;

	private ITimePathConfig _EntireTimePathConfigCache;

	private bool _EntireTimePathConfigInited;

	private List<IContinuesVariableSpeedSplinePoint> _PointsCache;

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

	public virtual int? TransitionSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionSpeed;
			}
			return PocoInterface?.TransitionSpeed;
		}
		set
		{
			GetOrCreatePoco().TransitionSpeed = value;
		}
	}

	public virtual ITimePathConfig? EntireTimePathConfig
	{
		get
		{
			if (_EntireTimePathConfigInited)
			{
				return _EntireTimePathConfigCache;
			}
			_EntireTimePathConfigInited = true;
			if (FbInstance != null)
			{
				_EntireTimePathConfigCache = ITimePathConfig.Create(FbInstance.EntireTimePathConfig);
			}
			else
			{
				_EntireTimePathConfigCache = PocoInterface?.EntireTimePathConfig;
			}
			return _EntireTimePathConfigCache;
		}
		set
		{
			GetOrCreatePoco().EntireTimePathConfig = value;
			_EntireTimePathConfigInited = false;
		}
	}

	public virtual EMoveCircleMode? CircleMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CircleMode;
			}
			return PocoInterface?.CircleMode;
		}
		set
		{
			GetOrCreatePoco().CircleMode = value;
		}
	}

	public virtual List<IContinuesVariableSpeedSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.IContinuesVariableSpeedSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<IContinuesVariableSpeedSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(IContinuesVariableSpeedSplinePoint.Create(points[i]));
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

	private IContinuesVariableSpeedMovementSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IContinuesVariableSpeedMovementSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IContinuesVariableSpeedMovementSpline_SetValue());
	}

	public static IContinuesVariableSpeedMovementSpline Create(Aki.TDConfigMgr.Component.Fb.IContinuesVariableSpeedMovementSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IContinuesVariableSpeedMovementSpline
		{
			FbInstance = instance
		};
	}

	public static IContinuesVariableSpeedMovementSpline CreateFromSetValue(IContinuesVariableSpeedMovementSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IContinuesVariableSpeedMovementSpline
		{
			PocoInterface = value
		};
	}

	public new IContinuesVariableSpeedMovementSpline_SetValue ToSetValue()
	{
		return new IContinuesVariableSpeedMovementSpline_SetValue
		{
			Type = Type,
			TransitionSpeed = TransitionSpeed,
			EntireTimePathConfig = EntireTimePathConfig,
			CircleMode = CircleMode,
			Points = Points
		};
	}
}
