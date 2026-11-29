using System;
using CSharpScript.Game.Render;
using UnrealEngine;

public class MotorcycleActorComponent : VehicleActorComponent
{
	private const int TEX_MIP_OFFSET = -10;

	private const int TEX_MIP_OFFSET_DEFAULT = 0;

	[StaticVariableRuleIgnore]
	protected static Rotator TmpRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	protected static Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	protected static Quat TmpQuat3 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector AirRotateInputInternal = Vector.Create();

	public Vector AirRotateInputProxy => AirRotateInputInternal;

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	public void SetAirRotateInput(IVector v)
	{
		AirRotateInputInternal.DeepCopy(v);
	}

	public override bool SetActorLocation(FVectorDouble value, string context = "unknown", bool sweep = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			return base.SetActorLocation(value, context, sweep);
		}
		if (!MathUtils.Instance.IsValidVector((IVector)(object)value, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "SetActorLocation的value无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			VehicleActorComponent.TmpVector.FromUeVector(ref value);
			VehicleActorComponent.TmpVector.SubtractionEqual(ActorLocationProxy);
			CachedDesiredActorLocation.FromUeVector(ref value);
			IsChangingLocation = true;
			VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), Quat.Identity, sweep);
			IsChangingLocation = false;
			CheckIsForbidSettingLocAndRot(Loc: true);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".SetActorLocation", (EKDMRecordType)1);
			}
		}
		ResetLocationCachedTime();
		OnTeleport();
		return false;
	}

	public override bool SetActorLocationNoTeleport(FVectorDouble value, string context = "unknown", bool sweep = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			base.SetActorLocationNoTeleport(value, context, sweep);
		}
		if (!MathUtils.Instance.IsValidVector((IVector)(object)value, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "SetActorLocation的value无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			VehicleActorComponent.TmpVector.FromUeVector(ref value);
			VehicleActorComponent.TmpVector.SubtractionEqual(ActorLocationProxy);
			CachedDesiredActorLocation.FromUeVector(ref value);
			IsChangingLocation = true;
			VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), Quat.Identity, sweep);
			IsChangingLocation = false;
			CheckIsForbidSettingLocAndRot(Loc: true);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".SetActorLocation", (EKDMRecordType)1);
			}
		}
		ResetLocationCachedTime();
		return false;
	}

	public override bool SetActorRotation(FRotator value, string context, bool sweep = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			return base.SetActorRotation(value, context, sweep);
		}
		bool result = false;
		if (!MathUtils.Instance.IsValidRotator((IRotator)(object)value, 100000000))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)31, "SetActorRotation NaN", default(ReadOnlySpan<(string, object)>));
			return result;
		}
		TmpRotator.FromUeRotator(ref value);
		TmpRotator.Quaternion(VehicleActorComponent.TmpQuat);
		ActorQuatProxy.Inverse(TmpQuat2);
		VehicleActorComponent.TmpQuat.Multiply(TmpQuat2, TmpQuat3);
		VehicleMoveComp.VehicleMovement.MoveMotorcycle(Vector.ZeroVector, TmpQuat3.ToUeQuat(), sweep);
		ResetRotationCachedTime();
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorRotation", (EKDMRecordType)1);
		}
		return result;
	}

	public override bool SetActorLocationAndRotation(FVectorDouble location, FRotator rotation, string context, bool sweep = false, ESetRotationPriority? priority = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			return base.SetActorLocationAndRotation(location, rotation, context, sweep, priority);
		}
		bool result = false;
		if (!MathUtils.Instance.IsValidVector((IVector)(object)location, 100000000) || !MathUtils.Instance.IsValidRotator((IRotator)(object)rotation, 100000000))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)31, "SetActorLocationAndRotation NaN", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		VehicleActorComponent.TmpVector.FromUeVector(ref location);
		VehicleActorComponent.TmpVector.SubtractionEqual(ActorLocationProxy);
		TmpRotator.FromUeRotator(ref rotation);
		TmpRotator.Quaternion(VehicleActorComponent.TmpQuat);
		ActorQuatProxy.Inverse(TmpQuat2);
		if (priority.HasValue)
		{
			FunctionRequestWithPriority<ESetRotationPriority> functionRequestWithPriority = new FunctionRequestWithPriority<ESetRotationPriority>();
			functionRequestWithPriority.ModuleName = context;
			functionRequestWithPriority.Priority = priority.Value;
			if (!SetRotationRequestProxy.DecideCall(functionRequestWithPriority))
			{
				VehicleActorComponent.TmpQuat.DeepCopy(Quat.IdentityProxy);
			}
		}
		VehicleActorComponent.TmpQuat.Multiply(TmpQuat2, TmpQuat3);
		VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), TmpQuat3.ToUeQuat(), sweep);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorLocationAndRotation", (EKDMRecordType)1);
		}
		ResetTransformCachedTime();
		OnTeleport();
		return result;
	}

	public override bool SetActorTransform(FTransformDouble value, string context, bool sweep = false, ESetRotationPriority? priority = null)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			return base.SetActorTransform(value, context, sweep, priority);
		}
		if (priority.HasValue)
		{
			FunctionRequestWithPriority<ESetRotationPriority> request = new FunctionRequestWithPriority<ESetRotationPriority>
			{
				ModuleName = context,
				Priority = priority.Value
			};
			if (!SetRotationRequestProxy.DecideCall(request))
			{
				FRotator actorRotation = ActorRotation;
				FQuat val = actorRotation.Quaternion();
				value.SetRotation(ref val);
			}
		}
		Vector tmpVector = VehicleActorComponent.TmpVector;
		FVectorDouble location = value.GetLocation();
		tmpVector.FromUeVector(ref location);
		VehicleActorComponent.TmpVector.SubtractionEqual(ActorLocationProxy);
		VehicleActorComponent.TmpQuat.FromUeQuat(value.GetRotation());
		ActorQuatProxy.Inverse(TmpQuat2);
		VehicleActorComponent.TmpQuat.Multiply(TmpQuat2, TmpQuat3);
		VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), TmpQuat3.ToUeQuat(), sweep);
		ResetTransformCachedTime();
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorTransform", (EKDMRecordType)1);
		}
		return false;
	}

	public override bool SetActorLocationAndRotationExceptMesh(FVectorDouble location, FRotator rotation, string context, bool sweep = false, ESetRotationPriority? priority = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (SkeletalMesh != null)
		{
			return SetActorLocationAndRotation(location, rotation, context, sweep, priority);
		}
		FTransformDouble val = ((USceneComponent)SkeletalMesh).D_K2_GetComponentToWorld();
		bool result = SetActorLocationAndRotation(location, rotation, context, sweep, priority);
		FHitResult val2 = new FHitResult();
		((USceneComponent)SkeletalMesh).D_K2_SetWorldTransform(ref val, false, ref val2, true);
		return result;
	}

	public override bool SetActorTransformExceptMesh(FTransformDouble value, string context, bool sweep = false, ESetRotationPriority? priority = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (SkeletalMesh != null)
		{
			return SetActorTransform(value, context, sweep, priority);
		}
		FTransformDouble val = ((USceneComponent)SkeletalMesh).D_K2_GetComponentToWorld();
		bool result = SetActorTransform(value, context, sweep, priority);
		FHitResult val2 = new FHitResult();
		((USceneComponent)SkeletalMesh).D_K2_SetWorldTransform(ref val, false, ref val2, true);
		return result;
	}

	public override void EnterFirstPersonMode()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		base.EnterFirstPersonMode();
		(ActorInternal as TsBaseVehicle)?.CharRenderingComponent?.SetMaterialPropertyFloatV2(RenderConfig.TexMipOffset, -10f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		Log.Instance.Info((ELogModule)311, (ELogAuthor)58, "设置摩托第一人称材质参数", default(ReadOnlySpan<(string, object)>));
	}

	public override void ExitFirstPersonMode()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		base.ExitFirstPersonMode();
		(ActorInternal as TsBaseVehicle)?.CharRenderingComponent?.SetMaterialPropertyFloatV2(RenderConfig.TexMipOffset, 0f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		Log.Instance.Info((ELogModule)311, (ELogAuthor)58, "还原摩托第一人称材质参数", default(ReadOnlySpan<(string, object)>));
	}

	public override void AddActorWorldOffset(FVectorDouble offset, string context = "unknown", bool sweep = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			base.AddActorWorldOffset(offset, context, sweep);
		}
		else if (!CheckIsForbidSettingLocAndRot(Loc: true))
		{
			VehicleActorComponent.TmpVector.FromUeVector(ref offset);
			VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), Quat.Identity, sweep);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldOffset", (EKDMRecordType)1);
			}
			ResetLocationCachedTime();
		}
	}

	public override void AddActorLocalOffset(FVectorDouble offset, string context = "unknown", bool sweep = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			base.AddActorLocalOffset(offset, context, sweep);
		}
		else if (!CheckIsForbidSettingLocAndRot(Loc: true))
		{
			VehicleActorComponent.TmpVector.FromUeVector(ref offset);
			ActorQuatProxy.RotateVector(VehicleActorComponent.TmpVector, VehicleActorComponent.TmpVector);
			VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), Quat.Identity, sweep);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorLocalOffset", (EKDMRecordType)1);
			}
			ResetLocationCachedTime();
		}
	}

	public override void AddActorWorldRotation(FRotator rotation, string context = "unknown", bool sweep = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			base.AddActorWorldRotation(rotation, context, sweep);
			return;
		}
		TmpRotator.FromUeRotator(ref rotation);
		VehicleMoveComp.VehicleMovement.MoveMotorcycle(Vector.ZeroVector, TmpRotator.Quaternion((Quat)null).ToUeQuat(), sweep);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldRotation", (EKDMRecordType)1);
		}
		ResetRotationCachedTime();
	}

	public override void AddActorLocalRotation(FRotator rotation, string context = "unknown", bool sweep = false)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			base.AddActorLocalRotation(rotation, context, sweep);
			return;
		}
		TmpRotator.FromUeRotator(ref rotation);
		TmpRotator.Quaternion(VehicleActorComponent.TmpQuat);
		ActorQuatProxy.Multiply(VehicleActorComponent.TmpQuat, TmpQuat2);
		ActorQuatProxy.Inverse(VehicleActorComponent.TmpQuat);
		TmpQuat2.Multiply(VehicleActorComponent.TmpQuat, TmpQuat3);
		VehicleMoveComp.VehicleMovement.MoveMotorcycle(Vector.ZeroVector, TmpQuat3.ToUeQuat(), sweep);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldRotation", (EKDMRecordType)1);
		}
		ResetRotationCachedTime();
	}

	public override void AddActorWorldOffsetAndQuat(FVectorDouble offset, FQuat quatOffset, string context = "unknown", bool sweep = false)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!sweep)
		{
			base.AddActorWorldOffsetAndQuat(offset, quatOffset, context, sweep);
			return;
		}
		VehicleActorComponent.TmpVector.FromUeVector(ref offset);
		VehicleMoveComp.VehicleMovement.MoveMotorcycle(VehicleActorComponent.TmpVector.ToUeVectorOld(), quatOffset, sweep);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldOffsetAndQuat", (EKDMRecordType)1);
		}
		ResetRotationCachedTime();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((MotorcycleActorComponent)(object)componentTemplate).AirRotateInputInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AirRotateInputInternal), "AirRotateInputInternal"))
		{
			return false;
		}
		return true;
	}
}
