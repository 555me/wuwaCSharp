using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IAirPassageSpline_SetValue
{
	public ESplineType Type;

	public string MiddleLineEffect;

	public string TailCircleEffect;

	public string MiddleCircleEffect;

	public string MiddleCircleOverlyingEffect;

	public float MiddleCircleSpace;

	public float MiddleCircleRadius;

	public float MovableRadius;

	public float Resistance;

	public float SpeedLimit;

	public float SprintSpeedLimit;

	public List<ICommonSplinePoint> Points;
}
