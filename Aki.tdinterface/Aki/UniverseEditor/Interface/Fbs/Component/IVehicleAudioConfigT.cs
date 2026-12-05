namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleAudioConfigT
{
	public float MinVehicleSpeed { get; set; }

	public float MaxVehicleSpeed { get; set; }

	public string AudioEvent { get; set; }

	public IVehicleAudioConfigT()
	{
		MinVehicleSpeed = 0f;
		MaxVehicleSpeed = 0f;
		AudioEvent = null;
	}
}
