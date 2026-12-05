namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class IAcmLimitedT
{
	public EAngularConstraintMotion Type { get; set; }

	public int LimitValue { get; set; }

	public IAcmLimitedT()
	{
		Type = EAngularConstraintMotion.ACM_Free;
		LimitValue = 0;
	}
}
