using AkiClient.Game.Aki.Data.Fight.Enum;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

internal class DirectAttachStrategy : IFollowShooterAttachStrategy
{
	public void OnAttach(USceneComponent sceneComponent, SLockOnFollowShooterAttachmentRule attachmentRule, USceneComponent targetComponent)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		sceneComponent.K2_AttachToComponent(targetComponent, attachmentRule.Socket, (EAttachmentRule)TEnumAsByte<BPEAttachmentRule>.op_Implicit(attachmentRule.AttachLocationRule), (EAttachmentRule)TEnumAsByte<BPEAttachmentRule>.op_Implicit(attachmentRule.AttachRotationRule), (EAttachmentRule)TEnumAsByte<BPEAttachmentRule>.op_Implicit(attachmentRule.AttachScaleRule), false, true);
		sceneComponent.SetAbsolute(attachmentRule.AbsoluteLocation, attachmentRule.AbsoluteRotation, attachmentRule.AbsoluteScale);
	}

	public void OnDetach(USceneComponent sceneComponent, SLockOnFollowShooterAttachmentRule attachmentRule)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		sceneComponent.K2_DetachFromComponent((EDetachmentRule)TEnumAsByte<BPEDetachmentRule>.op_Implicit(attachmentRule.DetachLocationRule), (EDetachmentRule)TEnumAsByte<BPEDetachmentRule>.op_Implicit(attachmentRule.DetachRotationRule), (EDetachmentRule)TEnumAsByte<BPEDetachmentRule>.op_Implicit(attachmentRule.DetachScaleRule), false);
	}

	public float? UpdateTransform(USceneComponent sceneComponent, IUpdateRotationParams @params)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		sceneComponent.SetAbsolute(false, true, false);
		FTransformDouble val = sceneComponent.D_K2_GetComponentToWorld();
		FRotator val2 = @params.AimTarget.ComputeTargetWorldRotator(val.GetLocation(), @params.RotateOffset);
		FQuat rotation = val.GetRotation();
		FQuat val3 = val2.Quaternion();
		float value = rotation.AngularDistance(ref val3) * 57.29578f;
		FRotator val4 = UKismetMathLibrary.RInterpTo(sceneComponent.K2_GetComponentRotation(), val2, @params.DeltaTimeMs / 1000f, @params.RotationInterpSpeed);
		sceneComponent.K2_SetWorldRotation(val4, false, ref WorldGlobal.SweepHitResult, true);
		return value;
	}
}
