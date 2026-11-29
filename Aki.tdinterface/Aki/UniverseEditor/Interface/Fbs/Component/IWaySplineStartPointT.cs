namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaySplineStartPointT
{
	public EWaySplinePointType Type { get; set; }

	public IVehicleGenerationConfigT GenerationConfig { get; set; }

	public IWaySplineStartPointT()
	{
		Type = EWaySplinePointType.Common;
		GenerationConfig = null;
	}
}
