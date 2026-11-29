namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public IVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
	}
}
