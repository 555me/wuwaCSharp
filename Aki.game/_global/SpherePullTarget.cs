using UnrealEngine;

public class SpherePullTarget : ISpherePullTarget
{
	public IVector Center { get; set; }

	public float Radius { get; set; }

	public float GroundHeight { get; set; }

	public IVector GravityDirection { get; set; }

	public CurveBase Curve { get; set; }
}
