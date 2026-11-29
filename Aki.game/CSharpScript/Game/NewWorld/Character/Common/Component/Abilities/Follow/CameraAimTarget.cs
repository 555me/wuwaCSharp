using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class CameraAimTarget : FollowShooterAimTarget
{
	public readonly float CameraForwardDistance;

	public readonly FVector UpVector;

	public CameraAimTarget(float cameraForwardDistance, FVector upVector)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CameraForwardDistance = cameraForwardDistance;
		UpVector = upVector;
	}

	protected override FRotator ComputeBaseRotator(FVectorDouble fromLocationDouble)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)Global.CharacterCameraManager).D_GetActorForwardVector();
		FVectorDouble val2 = Global.CharacterCameraManager.D_GetCameraLocation();
		FVectorDouble val3 = (ref val) * (double)CameraForwardDistance;
		FVectorDouble val4 = (ref val2) + (ref val3);
		val2 = (ref val4) - (ref fromLocationDouble);
		FVectorDouble safeNormal = val2.GetSafeNormal(0.0001);
		FVector val5 = safeNormal.ToVector();
		return UKuroAnimMathLibrary.LookRotation_ForwardFirst(ref val5, ref UpVector);
	}
}
