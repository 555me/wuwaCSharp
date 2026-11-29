using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IWaySpline_SetValue
{
	public ESplineType Type;

	public int RoadZoneId;

	public string? PcgRoadPathName;

	public bool? NoEntry;

	public IPavedWayConfig? PavedWayConfig;

	public List<IWaySplinePoint> Points;

	public List<int>? Last;

	public List<int>? Next;

	public int? Opposite;

	public float Width;
}
