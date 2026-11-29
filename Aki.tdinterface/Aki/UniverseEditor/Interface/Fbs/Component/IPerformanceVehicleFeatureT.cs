namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPerformanceVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public string PerformConfig { get; set; }

	public IPerformanceVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
		PerformConfig = null;
	}
}
