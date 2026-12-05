using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IButterflySpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IButterflySpline Instance;

	private List<IButterflySplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual List<IButterflySplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<IButterflySplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(IButterflySplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static IButterflySpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IButterflySpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IButterflySpline
		{
			Instance = instance.Value
		};
	}
}
