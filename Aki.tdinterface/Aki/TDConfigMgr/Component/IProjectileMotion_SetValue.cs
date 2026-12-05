namespace Aki.TDConfigMgr.Component;

public class IProjectileMotion_SetValue
{
	public EThrowMotion Type;

	public float Velocity;

	public float AngularVelocity;

	public string? CameraShake;

	public ISpeedCurveMotion? MatchSpeedCurve;
}
