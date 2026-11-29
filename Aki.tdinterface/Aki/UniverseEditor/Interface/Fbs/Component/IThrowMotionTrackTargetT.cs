using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowMotionTrackTargetT
{
	public EThrowMotion Type { get; set; }

	public float Velocity { get; set; }

	public string VelocityCurve { get; set; }

	public IVectorInfoT VelocityOffset { get; set; }

	public float AngularVelocity { get; set; }

	public string AngularVelocityCurve { get; set; }

	public IThrowMotionTrackTargetT()
	{
		Type = EThrowMotion.Projectile;
		Velocity = 0f;
		VelocityCurve = null;
		VelocityOffset = null;
		AngularVelocity = 0f;
		AngularVelocityCurve = null;
	}
}
