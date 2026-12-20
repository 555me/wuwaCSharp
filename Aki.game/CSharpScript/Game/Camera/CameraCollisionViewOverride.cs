namespace CSharpScript.Game.Camera;

public class CameraCollisionViewOverride
{
	public readonly Vector LastOutputLocation = Vector.Create();

	public readonly Vector Forward = Vector.Create();

	public float Fov;

	public float MaxArmLength;

	public float MinProbeRadius;

	public float InSpeed;

	public float OutSpeed;
}
