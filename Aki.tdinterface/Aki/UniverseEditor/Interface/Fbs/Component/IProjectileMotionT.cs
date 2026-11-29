namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProjectileMotionT
{
	public EThrowMotion Type { get; set; }

	public float Velocity { get; set; }

	public float AngularVelocity { get; set; }

	public string CameraShake { get; set; }

	public ISpeedCurveMotionT MatchSpeedCurve { get; set; }

	public IProjectileMotionT()
	{
		Type = EThrowMotion.Projectile;
		Velocity = 0f;
		AngularVelocity = 0f;
		CameraShake = null;
		MatchSpeedCurve = null;
	}
}
