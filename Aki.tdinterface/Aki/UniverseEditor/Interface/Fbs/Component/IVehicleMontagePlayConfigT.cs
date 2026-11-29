namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleMontagePlayConfigT
{
	public float MinMontageSpeedFactor { get; set; }

	public float MaxMontageSpeedFactor { get; set; }

	public float MinVehicleSpeed { get; set; }

	public float MaxVehicleSpeed { get; set; }

	public string TargetState { get; set; }

	public IVehicleMontagePlayConfigT()
	{
		MinMontageSpeedFactor = 0f;
		MaxMontageSpeedFactor = 0f;
		MinVehicleSpeed = 0f;
		MaxVehicleSpeed = 0f;
		TargetState = null;
	}
}
