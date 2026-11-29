using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ISwordRiderRailSpline_SetValue
{
	public ESplineType Type;

	public ESwordRiderRailWall WallType;

	public string? PathEffect;

	public List<ISwordRiderRailSplinePoint> Points;
}
