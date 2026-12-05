using System;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraConfigHandleData : UiCameraHandleData
{
	public override bool Refresh(UiCameraModel model)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!RefreshConfigData(model))
		{
			return false;
		}
		RefreshCommonCameraData(CameraSettings);
		Nullable val = CalculateTargetLocation(CameraSettings);
		Nullable val2 = CalculateTargetRotation(CameraSettings);
		if (!val.HasValue || !val2.HasValue)
		{
			return false;
		}
		Location = val.Value;
		Rotation = val2.Value;
		return true;
	}

	protected void RefreshCommonCameraData(SUiCameraAnimationSettings settings)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ArmLength = settings.ArmLength;
		FVector armOffsetLocation = settings.ArmOffsetLocation;
		ArmOffsetLocation = new FVectorDouble(ref armOffsetLocation);
		ArmOffsetRotation = settings.ArmOffsetRotation;
		ArmCollisionTest = settings.ArmCollisionTest;
		FieldOfView = settings.CameraFieldOfView;
		FocalDistance = settings.FocalDistance;
		Aperture = settings.Aperture;
		FocalRegion = settings.FocalRegion;
		PostProcessBlendWeight = settings.PostProcessBlendWeight;
	}

	protected virtual Nullable CalculateTargetLocation(SUiCameraAnimationSettings settings)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = CalculateDefaultLocation(settings);
		switch (TEnumAsByte<EUiCameraAnimationLocationType>.op_Implicit(settings.LocationType))
		{
		case EUiCameraAnimationLocationType.WorldLocation:
			return val;
		case EUiCameraAnimationLocationType.TargetLocation:
		{
			USkeletalMeshComponent targetSkeletalMesh = GetTargetSkeletalMesh();
			Nullable targetSkeletalMeshTransform = GetTargetSkeletalMeshTransform();
			AActor val2 = ((targetSkeletalMesh != null) ? ((UActorComponent)targetSkeletalMesh).GetOwner() : null);
			if (targetSkeletalMesh == null || !((UnrealObject)targetSkeletalMesh).IsValid() || !targetSkeletalMeshTransform.HasValue || val2 == null || !((UnrealObject)val2).IsValid())
			{
				return null;
			}
			FVectorDouble val3 = val2.D_K2_GetActorLocation();
			FVectorDouble val4 = ((USceneComponent)targetSkeletalMesh).D_K2_GetComponentLocation();
			if (val3.Equals(ref val4, 1E-08))
			{
				return val;
			}
			FTransformDouble value = targetSkeletalMeshTransform.Value;
			return UKismetMathLibrary.D_TransformLocation(ref value, val);
		}
		case EUiCameraAnimationLocationType.SocketLocation:
		{
			Nullable targetSkeletalMeshSocketTransform = GetTargetSkeletalMeshSocketTransform(settings.SocketName);
			if (!targetSkeletalMeshSocketTransform.HasValue)
			{
				return null;
			}
			FTransformDouble value = targetSkeletalMeshSocketTransform.Value;
			return UKismetMathLibrary.D_TransformLocation(ref value, val);
		}
		default:
			return null;
		}
	}

	protected virtual Nullable CalculateTargetRotation(SUiCameraAnimationSettings settings)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		Nullable result = CalculateDefaultRotation(settings);
		if (!result.HasValue)
		{
			return null;
		}
		switch (TEnumAsByte<EUiCameraAnimationRotationType>.op_Implicit(settings.RotationType))
		{
		case EUiCameraAnimationRotationType.WorldRotation:
			return result;
		case EUiCameraAnimationRotationType.TargetRotation:
		{
			AActor targetActor2 = GetTargetActor();
			if (targetActor2 == null || !((UnrealObject)targetActor2).IsValid())
			{
				return result;
			}
			FRotator val4 = new FRotator(0f, result.Value.Yaw, 0f);
			FTransformDouble val2 = targetActor2.D_GetTransform();
			return UKismetMathLibrary.D_TransformRotation(ref val2, val4);
		}
		case EUiCameraAnimationRotationType.CurrentCameraRotation:
		{
			FightCamera? fightCamera = CameraController.Instance.MainModel.FightCamera;
			FightCameraLogicComponent fightCameraLogicComponent = ((fightCamera != null) ? ((Entity)fightCamera).GetComponent<FightCameraLogicComponent>() : null);
			if (fightCameraLogicComponent == null)
			{
				return result;
			}
			Rotator rotator = Rotator.Create(0f, fightCameraLogicComponent.CameraRotationInGravity.Yaw, 0f);
			Rotator val3 = Rotator.Create();
			CameraUtility.GetRotatorInNormal(rotator, val3);
			return val3.ToUeRotator();
		}
		case EUiCameraAnimationRotationType.TargetForwardRotation:
		{
			AActor targetActor = GetTargetActor();
			USkeletalMeshComponent targetSkeletalMesh = GetTargetSkeletalMesh();
			if (targetActor == null || !((UnrealObject)targetActor).IsValid() || targetSkeletalMesh == null || !((UnrealObject)targetSkeletalMesh).IsValid())
			{
				return null;
			}
			FRotator relativeRotation = ((USceneComponent)targetSkeletalMesh).RelativeRotation;
			FRotator val = new FRotator(relativeRotation.Pitch + result.Value.Pitch, relativeRotation.Yaw + result.Value.Yaw, relativeRotation.Roll + result.Value.Roll);
			FTransformDouble val2 = targetActor.D_GetTransform();
			return UKismetMathLibrary.D_TransformRotation(ref val2, val);
		}
		default:
			return null;
		}
	}

	protected FVectorDouble CalculateDefaultLocation(SUiCameraAnimationSettings settings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble result = UKismetMathLibrary.Conv_VectorToVectorDouble(settings.Location);
		if (TargetType != EUiCameraAnimationTargetType.UiSceneRole && TargetType != EUiCameraAnimationTargetType.UiSceneSkeletal && TargetType != EUiCameraAnimationTargetType.UiVisionHandBook)
		{
			return result;
		}
		Nullable debugUiSceneLoadOffset = RenderModuleController.Instance.DebugUiSceneLoadOffset;
		if (!RenderModuleController.Instance.DebugInUiSceneRendering || !debugUiSceneLoadOffset.HasValue)
		{
			return result;
		}
		result.X += debugUiSceneLoadOffset.Value.X;
		result.Y += debugUiSceneLoadOffset.Value.Y;
		result.Z += debugUiSceneLoadOffset.Value.Z;
		return result;
	}

	protected Nullable CalculateDefaultRotation(SUiCameraAnimationSettings settings)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!settings.IsTrack)
		{
			return settings.Rotation;
		}
		FVector val = CameraController.Instance.MainModel.CameraLocation.ToUeVectorOld();
		FVector val2;
		if (settings.IsTrackWorldLocation)
		{
			val2 = settings.TrackLocation;
		}
		else
		{
			AActor targetActor = GetTargetActor();
			if (targetActor == null || !((UnrealObject)targetActor).IsValid())
			{
				return settings.Rotation;
			}
			FVectorDouble val3 = targetActor.D_K2_GetActorLocation();
			val2 = new FVector(Convert.ToSingle(val3.X + (double)settings.TrackLocation.X), Convert.ToSingle(val3.Y + (double)settings.TrackLocation.Y), Convert.ToSingle(val3.Z + (double)settings.TrackLocation.Z));
		}
		FRotator value = UKismetMathLibrary.FindLookAtRotation(ref val, ref val2);
		if (settings.bOverrideTrackPitch)
		{
			value.Pitch = settings.TrackPitchOverride;
		}
		return value;
	}

	protected Nullable GetTargetSkeletalMeshTransform()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent targetSkeletalMesh = GetTargetSkeletalMesh();
		if (targetSkeletalMesh == null || !((UnrealObject)targetSkeletalMesh).IsValid())
		{
			return null;
		}
		FQuat val = ((USceneComponent)targetSkeletalMesh).K2_GetComponentQuaternion();
		FVectorDouble val2 = ((USceneComponent)targetSkeletalMesh).D_K2_GetComponentLocation();
		FVectorDouble val3 = ((USceneComponent)targetSkeletalMesh).D_K2_GetComponentScale();
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		return new FTransformDouble(ref val, ref val2, ref val4);
	}

	protected Nullable GetTargetSkeletalMeshSocketTransform(string socketName)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent targetSkeletalMesh = GetTargetSkeletalMesh();
		Nullable dynamicFName = FNameUtil.GetDynamicFName(socketName);
		if (targetSkeletalMesh == null || !((UnrealObject)targetSkeletalMesh).IsValid() || FNameUtil.IsEmpty(dynamicFName) || !((USceneComponent)targetSkeletalMesh).DoesSocketExist(dynamicFName.Value))
		{
			return null;
		}
		return ((USceneComponent)targetSkeletalMesh).D_GetSocketTransform(dynamicFName.Value, (ERelativeTransformSpace)0);
	}
}
