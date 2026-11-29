using UnrealEngine;

public class GuideEffectSpline : IGuideEffectSpline
{
	public int EffectHandle { get; set; }

	public AActor SplineActor { get; set; }

	public USplineComponent SplineComp { get; set; }
}
