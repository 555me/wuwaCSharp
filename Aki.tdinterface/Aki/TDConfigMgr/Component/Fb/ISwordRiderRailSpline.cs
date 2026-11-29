using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISwordRiderRailSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISwordRiderRailSpline Instance;

	private List<ISwordRiderRailSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual ESwordRiderRailWall WallType => (ESwordRiderRailWall)Instance.WallType;

	public virtual string? PathEffect => Instance.PathEffect;

	public virtual List<ISwordRiderRailSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<ISwordRiderRailSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(ISwordRiderRailSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static ISwordRiderRailSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.ISwordRiderRailSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwordRiderRailSpline
		{
			Instance = instance.Value
		};
	}
}
