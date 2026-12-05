using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleGenerationConfigT
{
	public float Range { get; set; }

	public List<ISplineWayPointT> Destinations { get; set; }

	public List<TVehicleGenerationTypeUnion> VehicleConfig { get; set; }

	public float Cd { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IVehicleGenerationConfigT()
	{
		Range = 0f;
		Destinations = null;
		VehicleConfig = null;
		Cd = 0f;
		Offset = null;
	}
}
