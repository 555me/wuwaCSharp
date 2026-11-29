using UnrealEngine;

public interface ISpherePullTarget
{
	IVector Center { get; set; }

	float Radius { get; set; }

	float GroundHeight { get; set; }

	IVector GravityDirection { get; set; }

	CurveBase Curve { get; set; }
}
