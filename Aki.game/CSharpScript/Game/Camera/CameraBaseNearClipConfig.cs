namespace CSharpScript.Game.Camera;

public abstract class CameraBaseNearClipConfig(ECameraNearClipType nearClipType)
{
	public readonly ECameraNearClipType NearClipType = nearClipType;
}
