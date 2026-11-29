namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class VirtualPhotoCamera
{
	public readonly Vector Pivot = Vector.Create();

	public readonly Vector CameraCenter = Vector.Create();

	public readonly Vector MoveOffset = Vector.Create();

	public readonly Rotator PivotRotation = Rotator.Create();

	public readonly Vector PivotToCameraOffset = Vector.Create();

	public float Fov;

	public readonly Vector DesiredWorldLocation = Vector.Create();

	public readonly Rotator DesiredWorldRotation = Rotator.Create();

	public readonly Vector WorldLocation = Vector.Create();

	public readonly Rotator WorldRotation = Rotator.Create();
}
