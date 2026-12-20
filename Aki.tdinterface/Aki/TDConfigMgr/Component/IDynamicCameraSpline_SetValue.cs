using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IDynamicCameraSpline_SetValue
{
	public ESplineType Type;

	public List<int> Last;

	public List<int> Next;

	public float ArrivalRatio;

	public float BoundaryHysteresis;

	public string? CameraFollowConfig;

	public string? CameraConfig;

	public string? CameraShot;

	public List<ICommonSplinePoint> Points;
}
