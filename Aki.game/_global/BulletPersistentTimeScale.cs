using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BulletPersistentTimeScale
{
	public readonly Vector? CenterLocation;

	public readonly float Radius;

	public readonly float StartTime;

	public readonly int Priority;

	public readonly float TimeDilation;

	public readonly UCurveFloat? Curve;

	public readonly float Duration;

	public readonly ETimeScaleSourceType SourceType;

	public readonly int TimeScaleId;

	public BulletPersistentTimeScale(Vector? centerLocation, float radius, float startTime, int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, int timeScaleId)
	{
		CenterLocation = centerLocation;
		Radius = radius;
		StartTime = startTime;
		Priority = priority;
		TimeDilation = timeDilation;
		Curve = curve;
		Duration = duration;
		SourceType = sourceType;
		TimeScaleId = timeScaleId;
	}
}
