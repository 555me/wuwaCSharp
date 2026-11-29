using AkiClient.Game.Aki.Data.Camera;

namespace CSharpScript.Game.Camera.CameraSubModeController;

public class MovieCameraConfig
{
	public float SmoothFactor = 10f;

	public float SmoothDelta;

	public void Init(BP_MovieCameraConfig_C asset)
	{
		SmoothFactor = asset.ZSmoothFactor;
		SmoothDelta = asset.ZSmoothDelta;
	}
}
