using System;
using UnrealEngine;

public struct SetRtpcValueArgs(int? TransitionDuration, Nullable TransitionFadeCurve, AActor? Actor)
{
	public int? TransitionDuration = TransitionDuration;

	public Nullable TransitionFadeCurve = TransitionFadeCurve;

	public AActor? Actor = Actor;
}
