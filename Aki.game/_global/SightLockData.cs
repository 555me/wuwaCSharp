using UnrealEngine;

public class SightLockData
{
	public readonly float[] ClampYawLimit;

	public readonly float[] ClampPitchLimit;

	public readonly float[] PitchLimit;

	public readonly float[] YawLimit;

	public readonly float AssistLimit;

	public readonly FVector SightDirectInSightBone;

	public readonly FVector UpAxisInSightBone;

	public SightLockData(float[] clampYawLimit, float[] clampPitchLimit, float[] pitchLimit, float[] yawLimit, float assistLimit, FVector sightDirectInSightBone, FVector upAxisInSightBone)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ClampYawLimit = clampYawLimit;
		ClampPitchLimit = clampPitchLimit;
		PitchLimit = pitchLimit;
		YawLimit = yawLimit;
		AssistLimit = assistLimit;
		SightDirectInSightBone = sightDirectInSightBone;
		UpAxisInSightBone = upAxisInSightBone;
	}
}
