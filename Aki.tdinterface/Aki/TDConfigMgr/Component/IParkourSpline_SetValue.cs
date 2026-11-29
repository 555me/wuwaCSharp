using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IParkourSpline_SetValue
{
	public ESplineType Type;

	public bool IsRequireToEnd;

	public int CheckPointsRequire;

	public string CheckPointResource;

	public string? CheckPointsDestroyRes;

	public string? StartResource;

	public string? EndResource;

	public List<IParkourSplinePoint> Points;
}
