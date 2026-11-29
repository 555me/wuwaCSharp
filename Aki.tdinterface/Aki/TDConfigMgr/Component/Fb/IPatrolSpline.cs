using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolSpline Instance;

	private Aki.TDConfigMgr.Component.ICycleModeType _CycleOptionCache;

	private bool _CycleOptionInited;

	private List<IPatrolPositionRefreshConfig>? _PositionRefreshConfigsCache;

	private bool _PositionRefreshConfigsInited;

	private List<IPatrolSplinePoint> _PointsCache;

	private bool _PointsInited;

	private IPatrolRange? _PatrolRangeCache;

	private bool _PatrolRangeInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.ICycleModeType CycleOption
	{
		get
		{
			if (_CycleOptionInited)
			{
				return _CycleOptionCache;
			}
			_CycleOptionInited = true;
			_CycleOptionCache = ComponentReadHelper.ReadIPatrolSpline_CycleOption(Instance);
			return _CycleOptionCache;
		}
	}

	public virtual bool? IsNavigation
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsNavigation;
		}
	}

	public virtual float? TurnSpeed
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TurnSpeed;
		}
	}

	public virtual bool? IsFloating
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsFloating;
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
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int positionRefreshConfigsLength = Instance.PositionRefreshConfigsLength;
			_PositionRefreshConfigsCache = new List<IPatrolPositionRefreshConfig>(positionRefreshConfigsLength);
			for (int i = 0; i < positionRefreshConfigsLength; i++)
			{
				_PositionRefreshConfigsCache.Add(IPatrolPositionRefreshConfig.Create(Instance.PositionRefreshConfigs(i)));
			}
			return _PositionRefreshConfigsCache;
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
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<IPatrolSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(IPatrolSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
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
			_PatrolRangeCache = IPatrolRange.Create(Instance.PatrolRange);
			return _PatrolRangeCache;
		}
	}

	public static IPatrolSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolSpline
		{
			Instance = instance.Value
		};
	}
}
