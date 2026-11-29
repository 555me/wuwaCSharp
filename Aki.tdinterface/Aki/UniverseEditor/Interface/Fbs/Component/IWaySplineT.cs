using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaySplineT
{
	public ESplineType Type { get; set; }

	public int RoadZoneId { get; set; }

	public string PcgRoadPathName { get; set; }

	public bool NoEntry { get; set; }

	public IPavedWayConfigT PavedWayConfig { get; set; }

	public List<IWaySplinePointT> Points { get; set; }

	public List<int> Last { get; set; }

	public List<int> Next { get; set; }

	public int Opposite { get; set; }

	public float Width { get; set; }

	public byte NullMask { get; set; }

	public IWaySplineT()
	{
		Type = ESplineType.Common;
		RoadZoneId = 0;
		PcgRoadPathName = null;
		NoEntry = false;
		PavedWayConfig = new IPavedWayConfigT();
		Points = null;
		Last = null;
		Next = null;
		Opposite = 0;
		Width = 0f;
		NullMask = 0;
	}
}
