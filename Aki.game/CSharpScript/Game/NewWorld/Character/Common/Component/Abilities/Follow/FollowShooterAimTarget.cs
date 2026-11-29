using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public abstract class FollowShooterAimTarget
{
	protected abstract FRotator ComputeBaseRotator(FVectorDouble fromLocationDouble);

	public FRotator ComputeTargetWorldRotator(FVectorDouble fromLocationDouble, FRotator rotateOffset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = ComputeBaseRotator(fromLocationDouble);
		FQuat val2 = val.Quaternion();
		FQuat val3 = rotateOffset.Quaternion();
		FQuat val4 = (ref val2) * (ref val3);
		return val4.Rotator();
	}
}
