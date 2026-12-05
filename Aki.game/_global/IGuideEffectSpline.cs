using UnrealEngine;

public interface IGuideEffectSpline
{
	int EffectHandle { get; set; }

	AActor SplineActor { get; set; }

	USplineComponent SplineComp { get; set; }
}
