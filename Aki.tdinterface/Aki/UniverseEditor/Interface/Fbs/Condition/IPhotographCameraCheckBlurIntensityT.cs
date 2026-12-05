namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPhotographCameraCheckBlurIntensityT
{
	public EPhotographCameraCheckType Type { get; set; }

	public int MinBlurIntensity { get; set; }

	public int MaxBlurIntensity { get; set; }

	public IPhotographCameraCheckBlurIntensityT()
	{
		Type = EPhotographCameraCheckType.CameraTemplate;
		MinBlurIntensity = 0;
		MaxBlurIntensity = 0;
	}
}
