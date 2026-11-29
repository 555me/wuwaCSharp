using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IParkourSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IParkourSpline Instance;

	private List<IParkourSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual bool IsRequireToEnd => Instance.IsRequireToEnd;

	public virtual int CheckPointsRequire => Instance.CheckPointsRequire;

	public virtual string CheckPointResource => Instance.CheckPointResource;

	public virtual string? CheckPointsDestroyRes => Instance.CheckPointsDestroyRes;

	public virtual string? StartResource => Instance.StartResource;

	public virtual string? EndResource => Instance.EndResource;

	public virtual List<IParkourSplinePoint> Points
	{
		get
		{
			if (_PointsInited)
			{
				return _PointsCache;
			}
			_PointsInited = true;
			int pointsLength = Instance.PointsLength;
			_PointsCache = new List<IParkourSplinePoint>(pointsLength);
			for (int i = 0; i < pointsLength; i++)
			{
				_PointsCache.Add(IParkourSplinePoint.Create(Instance.Points(i)));
			}
			return _PointsCache;
		}
	}

	public static IParkourSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IParkourSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IParkourSpline
		{
			Instance = instance.Value
		};
	}
}
