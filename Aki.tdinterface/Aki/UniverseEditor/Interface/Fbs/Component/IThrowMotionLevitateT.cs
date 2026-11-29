namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowMotionLevitateT
{
	public EThrowMotion Type { get; set; }

	public float Velocity { get; set; }

	public string VelocityCurve { get; set; }

	public float MoveTime { get; set; }

	public float RayRadius { get; set; }

	public IRenderTrajectoryConfigT RenderTrajectoryConfig { get; set; }

	public byte NullMask { get; set; }

	public IThrowMotionLevitateT()
	{
		Type = EThrowMotion.Projectile;
		Velocity = 0f;
		VelocityCurve = null;
		MoveTime = 0f;
		RayRadius = 0f;
		RenderTrajectoryConfig = null;
		NullMask = 0;
	}
}
