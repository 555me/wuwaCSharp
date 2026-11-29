namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPlaneMovementOptimizationConfigT
{
	public EPerformanceOptimizationType Type { get; set; }

	public IPlaneMovementOptimizationConfigT()
	{
		Type = EPerformanceOptimizationType.PlaneMovementOptimization;
	}
}
