namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class IAcmLockedT
{
	public EAngularConstraintMotion Type { get; set; }

	public IAcmLockedT()
	{
		Type = EAngularConstraintMotion.ACM_Free;
	}
}
