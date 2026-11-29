namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class IAcmFreeT
{
	public EAngularConstraintMotion Type { get; set; }

	public IAcmFreeT()
	{
		Type = EAngularConstraintMotion.ACM_Free;
	}
}
