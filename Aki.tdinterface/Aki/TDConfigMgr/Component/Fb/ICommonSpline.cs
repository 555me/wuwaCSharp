using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICommonSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICommonSpline Instance;

	private List<ICommonSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual List<ICommonSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<ICommonSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(ICommonSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static ICommonSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.ICommonSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonSpline
		{
			Instance = instance.Value
		};
	}
}
