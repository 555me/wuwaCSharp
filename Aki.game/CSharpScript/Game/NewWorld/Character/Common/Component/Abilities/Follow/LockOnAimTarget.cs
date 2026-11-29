using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class LockOnAimTarget : FollowShooterAimTarget
{
	public readonly FVectorDouble TargetLocationDouble;

	public LockOnAimTarget(FVectorDouble targetLocationDouble)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		TargetLocationDouble = targetLocationDouble;
	}

	protected override FRotator ComputeBaseRotator(FVectorDouble fromLocationDouble)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return UKismetMathLibrary.D_FindLookAtRotation(ref fromLocationDouble, ref TargetLocationDouble);
	}
}
