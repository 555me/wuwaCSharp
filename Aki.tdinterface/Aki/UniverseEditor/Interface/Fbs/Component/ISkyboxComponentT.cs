namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISkyboxComponentT
{
	public bool Disabled { get; set; }

	public string WeatherDataAsset { get; set; }

	public string PPTODDataAsset { get; set; }

	public int SkyboxSetting { get; set; }

	public float FadeTime { get; set; }

	public float Priority { get; set; }

	public TTriggerModeUnion TriggerMode { get; set; }

	public byte NullMask { get; set; }

	public ISkyboxComponentT()
	{
		Disabled = false;
		WeatherDataAsset = null;
		PPTODDataAsset = null;
		SkyboxSetting = 0;
		FadeTime = 0f;
		Priority = 0f;
		TriggerMode = null;
		NullMask = 0;
	}
}
