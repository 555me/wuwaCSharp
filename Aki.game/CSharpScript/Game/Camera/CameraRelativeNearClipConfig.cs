namespace CSharpScript.Game.Camera;

public class CameraRelativeNearClipConfig(ECameraRelativeNearClipTargetType targetType, float distance) : CameraBaseNearClipConfig(ECameraNearClipType.Relative)
{
	public readonly ECameraRelativeNearClipTargetType TargetType = targetType;

	public readonly float Distance = distance;
}
