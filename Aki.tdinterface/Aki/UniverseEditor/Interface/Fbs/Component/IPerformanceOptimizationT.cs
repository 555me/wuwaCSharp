namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPerformanceOptimizationT
{
	public EPerformanceOptimizationType Type { get; set; }

	public IPerformanceOptimizationT()
	{
		Type = EPerformanceOptimizationType.PlaneMovementOptimization;
	}
}
