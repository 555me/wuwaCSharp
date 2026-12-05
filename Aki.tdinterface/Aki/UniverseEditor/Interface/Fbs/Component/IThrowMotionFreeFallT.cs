using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowMotionFreeFallT
{
	public EThrowMotion Type { get; set; }

	public IVectorInfoT Velocity { get; set; }

	public IAngularVelocityConfigT AngularVelocity { get; set; }

	public IThrowMotionFreeFallT()
	{
		Type = EThrowMotion.Projectile;
		Velocity = null;
		AngularVelocity = null;
	}
}
