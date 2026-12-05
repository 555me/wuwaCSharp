using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleAnimationComponent : VehicleAnimationComponent
{
	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedForceAfterTickInternal => true;

	protected override bool OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		if (((USceneComponent)Mesh).DoesSocketExist(VehicleAnimationComponent.CameraPosition))
		{
			Vector cameraPositionOffset = CameraPositionOffset;
			FVectorDouble refBoneComponentPosition = Mesh.GetRefBoneComponentPosition(((USkinnedMeshComponent)Mesh).GetSocketBoneName(VehicleAnimationComponent.CameraPosition));
			cameraPositionOffset.FromUeVector(ref refBoneComponentPosition);
		}
		else if (((USceneComponent)Mesh).DoesSocketExist(VehicleAnimationComponent.SeatProp01))
		{
			Vector cameraPositionOffset2 = CameraPositionOffset;
			FVectorDouble refBoneComponentPosition = Mesh.GetRefBoneComponentPosition(((USkinnedMeshComponent)Mesh).GetSocketBoneName(VehicleAnimationComponent.SeatProp01));
			cameraPositionOffset2.FromUeVector(ref refBoneComponentPosition);
		}
		Mesh.bUpdateChildTransInDelayComplete = true;
		((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>()?.StartForceDisableAnimDelay(EForceDisableAnimDelayReason.Motorcycle);
		return true;
	}

	public override void GetCameraPosition(Vector @out, Nullable socketName = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		if (!FNameUtil.IsEmpty(socketName))
		{
			FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(socketName.Value);
			@out.DeepCopy(ref val);
			return;
		}
		switch (CameraPositionType)
		{
		case ECameraPositionType.CameraPosition:
			if (HasModelBuffer())
			{
				Quat tmpQuat = TmpQuat;
				FTransformDouble val2 = ((USceneComponent)Mesh).D_K2_GetComponentToWorld();
				tmpQuat.DeepCopy(val2.GetRotation());
				BufferShowTransform.GetRotation().Inverse(TmpQuat2);
				TmpQuat2.Multiply(TmpQuat, TmpQuat);
				TmpQuat.RotateVector(CameraPositionOffset, TmpDirect);
				ActorComp.ActorLocationProxy.Addition(TmpDirect, @out);
			}
			else
			{
				ActorComp.ActorQuatProxy.RotateVector(CameraPositionOffset, TmpDirect);
				ActorComp.ActorLocationProxy.Addition(TmpDirect, @out);
			}
			break;
		case ECameraPositionType.SeatProp01:
		{
			FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(VehicleAnimationComponent.SeatProp01);
			@out.FromUeVector(ref val);
			break;
		}
		default:
			ActorComp.ActorUpProxy.Multiply((double)(0.5f * ((AKuroBaseVehicle)ActorComp.Actor).VehicleMovementComponent.VehicleShapeBounds.BoxExtent.Z), TmpDirect);
			ActorComp.ActorLocationProxy.Addition(TmpDirect, @out);
			break;
		}
	}
}
