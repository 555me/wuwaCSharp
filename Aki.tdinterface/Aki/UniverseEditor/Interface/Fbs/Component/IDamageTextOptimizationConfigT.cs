namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDamageTextOptimizationConfigT
{
	public EPerformanceOptimizationType Type { get; set; }

	public bool UseRange { get; set; }

	public byte NullMask { get; set; }

	public IDamageTextOptimizationConfigT()
	{
		Type = EPerformanceOptimizationType.PlaneMovementOptimization;
		UseRange = false;
		NullMask = 0;
	}
}
