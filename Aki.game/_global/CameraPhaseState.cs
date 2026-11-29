using System.Runtime.CompilerServices;
using UnrealEngine;

internal class CameraPhaseState : ICameraPhaseState
{
	public ECameraPhaseType PhaseType { get; set; }

	public Vector StartPos { get; set; } = Vector.Create();

	public Rotator StartRot { get; set; } = Rotator.Create();

	public float StartFov { get; set; }

	public Vector TargetPos { get; set; } = Vector.Create();

	public Rotator TargetRot { get; set; } = Rotator.Create();

	public float TargetFov { get; set; }

	public float Duration { get; set; }

	public float ElapsedTime { get; set; }

	public FVectorDouble PerformancePos
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FRotator PerformanceRot
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float PerformanceFov { get; set; }
}
