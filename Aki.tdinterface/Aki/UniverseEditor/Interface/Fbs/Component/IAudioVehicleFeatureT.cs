namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAudioVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public IVehicleAudioConfigT AudioConfigs { get; set; }

	public IAudioVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
		AudioConfigs = null;
	}
}
