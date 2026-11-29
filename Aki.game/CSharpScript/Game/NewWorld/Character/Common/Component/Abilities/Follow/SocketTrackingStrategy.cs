using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

internal class SocketTrackingStrategy : IFollowShooterAttachStrategy
{
	private readonly Dictionary<USceneComponent, ISocketTrackingInfo> TrackingMap = new Dictionary<USceneComponent, ISocketTrackingInfo>();

	public void OnAttach(USceneComponent sceneComponent, SLockOnFollowShooterAttachmentRule attachmentRule, USceneComponent targetComponent)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		TrackingMap[sceneComponent] = new SocketTrackingInfo
		{
			TargetComponent = new WeakReference<USceneComponent>(targetComponent),
			SocketName = attachmentRule.Socket
		};
		FTransformDouble val = targetComponent.D_GetSocketTransform(attachmentRule.Socket, (ERelativeTransformSpace)0);
		sceneComponent.D_K2_SetWorldTransform(ref val, false, ref WorldGlobal.SweepHitResult, true);
	}

	public void OnDetach(USceneComponent sceneComponent, SLockOnFollowShooterAttachmentRule attachmentRule)
	{
		TrackingMap.Remove(sceneComponent);
	}

	public void ClearForSceneComponent(USceneComponent sceneComponent)
	{
		TrackingMap.Remove(sceneComponent);
	}

	public float? UpdateTransform(USceneComponent sceneComponent, IUpdateRotationParams @params)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		ISocketTrackingInfo validTrackingInfo = GetValidTrackingInfo(sceneComponent);
		if (validTrackingInfo == null)
		{
			return null;
		}
		validTrackingInfo.TargetComponent.TryGetTarget(out USceneComponent target);
		if (target == null || !((UnrealObject)target).IsValid())
		{
			return null;
		}
		FVectorDouble fromLocationDouble = target.D_K2_GetComponentLocation();
		FRotator val = @params.AimTarget.ComputeTargetWorldRotator(fromLocationDouble, @params.RotateOffset);
		FRotator fakeParentRotation = UKismetMathLibrary.RInterpTo(DeriveFakeParentRotation(sceneComponent, validTrackingInfo) ?? sceneComponent.K2_GetComponentRotation(), val, @params.DeltaTimeMs / 1000f, @params.RotationInterpSpeed);
		FQuat val2 = fakeParentRotation.Quaternion();
		FQuat val3 = val.Quaternion();
		float value = val2.AngularDistance(ref val3) * 57.29578f;
		Nullable val4 = ComputeFakeSocketWorldTransform(validTrackingInfo, fakeParentRotation);
		if (val4.HasValue)
		{
			FTransformDouble value2 = val4.Value;
			sceneComponent.D_K2_SetWorldTransform(ref value2, false, ref WorldGlobal.SweepHitResult, true);
		}
		return value;
	}

	private ISocketTrackingInfo? GetValidTrackingInfo(USceneComponent sceneComponent)
	{
		if (!TrackingMap.TryGetValue(sceneComponent, out ISocketTrackingInfo value))
		{
			return null;
		}
		value.TargetComponent.TryGetTarget(out USceneComponent target);
		if (target == null || !((UnrealObject)target).IsValid())
		{
			TrackingMap.Remove(sceneComponent);
			return null;
		}
		return value;
	}

	private Nullable ComputeFakeSocketWorldTransform(ISocketTrackingInfo trackingInfo, FRotator fakeParentRotation)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		trackingInfo.TargetComponent.TryGetTarget(out USceneComponent target);
		if (target == null || !((UnrealObject)target).IsValid())
		{
			return null;
		}
		FTransformDouble val = target.D_GetSocketTransform(trackingInfo.SocketName, (ERelativeTransformSpace)2);
		FTransformDouble val2 = target.D_K2_GetComponentToWorld();
		FTransformDouble val3 = UKismetMathLibrary.MakeTransformDouble(val2.GetLocation(), fakeParentRotation, val2.GetScale3D());
		return UKismetMathLibrary.D_ComposeTransforms(ref val, ref val3);
	}

	private Nullable DeriveFakeParentRotation(USceneComponent sceneComponent, ISocketTrackingInfo trackingInfo)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		trackingInfo.TargetComponent.TryGetTarget(out USceneComponent target);
		if (target == null || !((UnrealObject)target).IsValid())
		{
			return null;
		}
		FTransformDouble val = target.D_GetSocketTransform(trackingInfo.SocketName, (ERelativeTransformSpace)2);
		FRotator val2 = sceneComponent.K2_GetComponentRotation();
		FQuat val3 = val.GetRotation();
		FQuat val4 = val3.Inverse();
		val3 = val2.Quaternion();
		FQuat val5 = (ref val3) * (ref val4);
		return val5.Rotator();
	}
}
