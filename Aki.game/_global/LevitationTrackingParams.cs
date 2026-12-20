using System.Collections.Generic;
using UnrealEngine;

internal sealed class LevitationTrackingParams
{
	public float Duration;

	public float Elapsed;

	public ELevitationLockReason LockReason;

	public ELevitationTrackingPhase TrackingPhase;

	public readonly Vector LockedDirection = Vector.Create();

	public readonly Vector Target = Vector.Create();

	public readonly Vector TargetDirection = Vector.Create();

	public float TargetDistance;

	public float TargetRadius;

	public List<int> StopTags = new List<int>();

	public float LogicPitch;

	public bool IsAnglePaused;

	public readonly Vector Facing = Vector.Create();

	public EMovementMode PreviousMovementMode;

	public byte PreviousCustomMovementMode;

	public bool IsPitchTagHeld;

	public bool IsOverrideHeld;

	public bool IsMovementModeHeld;
}
