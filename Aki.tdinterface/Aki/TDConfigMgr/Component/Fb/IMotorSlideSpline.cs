using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorSlideSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorSlideSpline Instance;

	private List<IMotorSlideSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual float RangeRadius => Instance.RangeRadius;

	public virtual List<IMotorSlideSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<IMotorSlideSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(IMotorSlideSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static IMotorSlideSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorSlideSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorSlideSpline
		{
			Instance = instance.Value
		};
	}
}
