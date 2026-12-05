using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IParkourSplineT
{
	public ESplineType Type { get; set; }

	public bool IsRequireToEnd { get; set; }

	public int CheckPointsRequire { get; set; }

	public string CheckPointResource { get; set; }

	public string CheckPointsDestroyRes { get; set; }

	public string StartResource { get; set; }

	public string EndResource { get; set; }

	public List<IParkourSplinePointT> Points { get; set; }

	public IParkourSplineT()
	{
		Type = ESplineType.Common;
		IsRequireToEnd = false;
		CheckPointsRequire = 0;
		CheckPointResource = null;
		CheckPointsDestroyRes = null;
		StartResource = null;
		EndResource = null;
		Points = null;
	}
}
