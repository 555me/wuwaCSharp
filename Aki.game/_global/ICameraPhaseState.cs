using UnrealEngine;

internal interface ICameraPhaseState
{
	ECameraPhaseType PhaseType { get; set; }

	Vector StartPos { get; set; }

	Rotator StartRot { get; set; }

	float StartFov { get; set; }

	Vector TargetPos { get; set; }

	Rotator TargetRot { get; set; }

	float TargetFov { get; set; }

	float Duration { get; set; }

	float ElapsedTime { get; set; }

	FVectorDouble PerformancePos { get; set; }

	FRotator PerformanceRot { get; set; }

	float PerformanceFov { get; set; }
}
