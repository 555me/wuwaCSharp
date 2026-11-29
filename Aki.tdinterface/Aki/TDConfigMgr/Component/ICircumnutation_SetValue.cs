namespace Aki.TDConfigMgr.Component;

public class ICircumnutation_SetValue
{
	public EThrowMotion Type;

	public float Velocity;

	public string? VelocityCurve;

	public EDirection Direction;

	public float AngularVelocity;

	public float RotationSpeed;

	public string? AngularVelocityCurve;

	public IRenderTrajectoryConfig? RenderTrajectoryConfig;
}
