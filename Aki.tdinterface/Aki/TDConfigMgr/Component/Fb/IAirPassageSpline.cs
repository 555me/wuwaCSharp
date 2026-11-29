using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAirPassageSpline : ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAirPassageSpline Instance;

	private List<ICommonSplinePoint> _PointsCache;

	private bool _PointsInited;

	public override ESplineType Type => (ESplineType)Instance.Type;

	public virtual string MiddleLineEffect => Instance.MiddleLineEffect;

	public virtual string TailCircleEffect => Instance.TailCircleEffect;

	public virtual string MiddleCircleEffect => Instance.MiddleCircleEffect;

	public virtual string MiddleCircleOverlyingEffect => Instance.MiddleCircleOverlyingEffect;

	public virtual float MiddleCircleSpace => Instance.MiddleCircleSpace;

	public virtual float MiddleCircleRadius => Instance.MiddleCircleRadius;

	public virtual float MovableRadius => Instance.MovableRadius;

	public virtual float Resistance => Instance.Resistance;

	public virtual float SpeedLimit => Instance.SpeedLimit;

	public virtual float SprintSpeedLimit => Instance.SprintSpeedLimit;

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

	public static IAirPassageSpline Create(Aki.UniverseEditor.Interface.Fbs.Component.IAirPassageSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAirPassageSpline
		{
			Instance = instance.Value
		};
	}
}
