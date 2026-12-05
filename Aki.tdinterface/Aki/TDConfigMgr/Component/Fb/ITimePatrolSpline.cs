using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimePatrolSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimePatrolSpline Instance;

	private List<ITimePatrolSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual List<ITimePatrolSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<ITimePatrolSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(ITimePatrolSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static ITimePatrolSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimePatrolSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimePatrolSpline
		{
			Instance = instance.Value
		};
	}
}
