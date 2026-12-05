using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolSpline : ISplineType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrolSpline? FbInstance;

	protected new IPatrolSpline_SetValue? PocoInterface;

	private List<IPatrolPositionRefreshConfig>? _PositionRefreshConfigsCache;

	private bool _PositionRefreshConfigsInited;

	private List<IPatrolSplinePoint> _PointsCache;

	private bool _PointsInited;

	private IPatrolRange _PatrolRangeCache;

	private bool _PatrolRangeInited;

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

	public virtual ICycleModeType? CycleOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CycleOption;
			}
			return PocoInterface?.CycleOption;
		}
		set
		{
			GetOrCreatePoco().CycleOption = value;
		}
	}

	public virtual bool? IsNavigation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNavigation;
			}
			return PocoInterface?.IsNavigation;
		}
		set
		{
			GetOrCreatePoco().IsNavigation = value;
		}
	}

	public virtual float? TurnSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TurnSpeed;
			}
			return PocoInterface?.TurnSpeed;
		}
		set
		{
			GetOrCreatePoco().TurnSpeed = value;
		}
	}

	public virtual bool? IsFloating
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFloating;
			}
			return PocoInterface?.IsFloating;
		}
		set
		{
			GetOrCreatePoco().IsFloating = value;
		}
	}

	public virtual List<IPatrolPositionRefreshConfig>? PositionRefreshConfigs
	{
		get
		{
			if (_PositionRefreshConfigsInited)
			{
				return _PositionRefreshConfigsCache;
			}
			_PositionRefreshConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshConfig> positionRefreshConfigs = FbInstance.PositionRefreshConfigs;
				if (positionRefreshConfigs != null)
				{
					_PositionRefreshConfigsCache = new List<IPatrolPositionRefreshConfig>(positionRefreshConfigs.Count);
					for (int i = 0; i < positionRefreshConfigs.Count; i++)
					{
						_PositionRefreshConfigsCache.Add(IPatrolPositionRefreshConfig.Create(positionRefreshConfigs[i]));
					}
				}
			}
			else
			{
				_PositionRefreshConfigsCache = PocoInterface?.PositionRefreshConfigs;
			}
			return _PositionRefreshConfigsCache;
		}
		set
		{
			GetOrCreatePoco().PositionRefreshConfigs = value;
			_PositionRefreshConfigsInited = false;
		}
	}

	public virtual List<IPatrolSplinePoint> Points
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
				List<Aki.TDConfigMgr.Component.Fb.IPatrolSplinePoint> points = FbInstance.Points;
				if (points != null)
				{
					_PointsCache = new List<IPatrolSplinePoint>(points.Count);
					for (int i = 0; i < points.Count; i++)
					{
						_PointsCache.Add(IPatrolSplinePoint.Create(points[i]));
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

	public virtual IPatrolRange? PatrolRange
	{
		get
		{
			if (_PatrolRangeInited)
			{
				return _PatrolRangeCache;
			}
			_PatrolRangeInited = true;
			if (FbInstance != null)
			{
				_PatrolRangeCache = IPatrolRange.Create(FbInstance.PatrolRange);
			}
			else
			{
				_PatrolRangeCache = PocoInterface?.PatrolRange;
			}
			return _PatrolRangeCache;
		}
		set
		{
			GetOrCreatePoco().PatrolRange = value;
			_PatrolRangeInited = false;
		}
	}

	private IPatrolSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolSpline_SetValue());
	}

	public static IPatrolSpline Create(Aki.TDConfigMgr.Component.Fb.IPatrolSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolSpline
		{
			FbInstance = instance
		};
	}

	public static IPatrolSpline CreateFromSetValue(IPatrolSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolSpline
		{
			PocoInterface = value
		};
	}

	public new IPatrolSpline_SetValue ToSetValue()
	{
		return new IPatrolSpline_SetValue
		{
			Type = Type,
			CycleOption = CycleOption,
			IsNavigation = IsNavigation,
			TurnSpeed = TurnSpeed,
			IsFloating = IsFloating,
			PositionRefreshConfigs = PositionRefreshConfigs,
			Points = Points,
			PatrolRange = PatrolRange
		};
	}
}
