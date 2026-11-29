namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircumnutationT
{
	public EThrowMotion Type { get; set; }

	public float Velocity { get; set; }

	public string VelocityCurve { get; set; }

	public EDirection Direction { get; set; }

	public float AngularVelocity { get; set; }

	public float RotationSpeed { get; set; }

	public string AngularVelocityCurve { get; set; }

	public IRenderTrajectoryConfigT RenderTrajectoryConfig { get; set; }

	public ICircumnutationT()
	{
		Type = EThrowMotion.Projectile;
		Velocity = 0f;
		VelocityCurve = null;
		Direction = EDirection.Right;
		AngularVelocity = 0f;
		RotationSpeed = 0f;
		AngularVelocityCurve = null;
		RenderTrajectoryConfig = null;
	}
}
