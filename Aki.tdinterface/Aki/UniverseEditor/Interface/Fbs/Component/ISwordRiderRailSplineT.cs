using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISwordRiderRailSplineT
{
	public ESplineType Type { get; set; }

	public ESwordRiderRailWall WallType { get; set; }

	public string PathEffect { get; set; }

	public List<ISwordRiderRailSplinePointT> Points { get; set; }

	public ISwordRiderRailSplineT()
	{
		Type = ESplineType.Common;
		WallType = ESwordRiderRailWall.Inner;
		PathEffect = null;
		Points = null;
	}
}
