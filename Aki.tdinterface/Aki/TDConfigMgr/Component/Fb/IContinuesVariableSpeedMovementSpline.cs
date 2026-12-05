using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IContinuesVariableSpeedMovementSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IContinuesVariableSpeedMovementSpline Instance;

	private ITimePathConfig? _EntireTimePathConfigCache;

	private bool _EntireTimePathConfigInited;

	private List<IContinuesVariableSpeedSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual int? TransitionSpeed
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TransitionSpeed;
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
			_EntireTimePathConfigCache = ITimePathConfig.Create(Instance.EntireTimePathConfig);
			return _EntireTimePathConfigCache;
		}
	}

	public virtual EMoveCircleMode? CircleMode
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EMoveCircleMode)Instance.CircleMode;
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
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<IContinuesVariableSpeedSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(IContinuesVariableSpeedSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static IContinuesVariableSpeedMovementSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IContinuesVariableSpeedMovementSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IContinuesVariableSpeedMovementSpline
		{
			Instance = instance.Value
		};
	}
}
