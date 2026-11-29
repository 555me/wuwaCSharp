namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class IAngularConstraintMotionT
{
	public EAngularConstraintMotion Type { get; set; }

	public IAngularConstraintMotionT()
	{
		Type = EAngularConstraintMotion.ACM_Free;
	}
}
