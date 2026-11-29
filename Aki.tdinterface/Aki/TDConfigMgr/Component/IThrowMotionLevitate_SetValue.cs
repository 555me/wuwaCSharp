namespace Aki.TDConfigMgr.Component;

public class IThrowMotionLevitate_SetValue
{
	public EThrowMotion Type;

	public float Velocity;

	public string? VelocityCurve;

	public float MoveTime;

	public float? RayRadius;

	public IRenderTrajectoryConfig? RenderTrajectoryConfig;
}
