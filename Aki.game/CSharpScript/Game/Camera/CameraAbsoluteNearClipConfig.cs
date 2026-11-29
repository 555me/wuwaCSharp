namespace CSharpScript.Game.Camera;

public class CameraAbsoluteNearClipConfig(float distance) : CameraBaseNearClipConfig(ECameraNearClipType.Absolute)
{
	public readonly float Distance = distance;
}
