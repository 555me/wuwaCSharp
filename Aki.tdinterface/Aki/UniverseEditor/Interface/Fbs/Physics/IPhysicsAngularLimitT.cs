using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class IPhysicsAngularLimitT
{
	public TAngularConstraintMotionUnion Swing1Motion { get; set; }

	public TAngularConstraintMotionUnion Swing2Motion { get; set; }

	public TAngularConstraintMotionUnion TwistMotion { get; set; }

	public IVectorInfoT AngularRotationOffset { get; set; }

	public IPhysicsAngularLimitT()
	{
		Swing1Motion = null;
		Swing2Motion = null;
		TwistMotion = null;
		AngularRotationOffset = null;
	}
}
