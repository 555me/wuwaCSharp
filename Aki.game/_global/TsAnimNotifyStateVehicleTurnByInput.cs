using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateVehicleTurnByInput.TsAnimNotifyStateVehicleTurnByInput_C")]
public class TsAnimNotifyStateVehicleTurnByInput : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector1 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat3 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateVehicleTurnByInput.TsAnimNotifyStateVehicleTurnByInput_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_EnableMinSpeedFixUp;

	private static int __PropertyOffset_MinSpeed;

	private static int __PropertyOffset_EnableRollBalanceFixUp;

	private static int __PropertyOffset_RollInterpolationSpeed;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float TurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableMinSpeedFixUp
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableMinSpeedFixUp);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableMinSpeedFixUp) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableRollBalanceFixUp
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableRollBalanceFixUp);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableRollBalanceFixUp) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RollInterpolationSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollInterpolationSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollInterpolationSpeed) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateVehicleTurnByInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseVehicle))
		{
			return false;
		}
		VehicleActorComponent? vehicleActorComponent = (owner as TsBaseVehicle).VehicleActorComponent;
		Entity obj = ((vehicleActorComponent != null) ? ((EntityComponent)vehicleActorComponent).Entity : null);
		VehicleMoveComponent vehicleMoveComponent = ((obj != null) ? obj.GetComponent<VehicleMoveComponent>() : null);
		if (vehicleActorComponent == null || vehicleMoveComponent == null)
		{
			return false;
		}
		KeepVelocity(owner as TsBaseVehicle);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateVehicleTurnByInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseVehicle tsBaseVehicle))
		{
			return false;
		}
		VehicleActorComponent vehicleActorComponent = tsBaseVehicle.VehicleActorComponent;
		Vector inputDirectProxy = tsBaseVehicle.VehicleActorComponent.InputDirectProxy;
		GravityUtils.Instance.GetBaseQuatInGravityForActor(vehicleActorComponent, TmpQuat);
		TmpQuat.Inverse(TmpQuat2);
		double num = (double)TurnSpeed * inputDirectProxy.Y * (double)frameDeltaTime;
		TmpRotator.Set(0f, (float)num, 0f);
		TmpQuat.Multiply(TmpRotator.Quaternion((Quat)null), TmpQuat3);
		TmpQuat3.Multiply(TmpQuat2, TmpQuat);
		TmpQuat.RotateVector(vehicleActorComponent.ActorVelocityProxy, TmpVector1);
		vehicleActorComponent.VehicleMoveComp.SetForceSpeed((IVector)(object)TmpVector1);
		TmpQuat.Multiply(vehicleActorComponent.ActorQuatProxy, TmpQuat2);
		TmpQuat3.DeepCopy(TmpQuat2);
		if (EnableRollBalanceFixUp)
		{
			Vector.CrossProduct(vehicleActorComponent.ActorForwardProxy, vehicleActorComponent.ActorGravityDirectProxy, TmpVector1);
			double value = Vector.DotProduct(vehicleActorComponent.ActorRightProxy, TmpVector1);
			double num2 = Vector.DotProduct(vehicleActorComponent.ActorUpProxy, TmpVector1);
			double num3 = 90.0 - Math.Acos(MathUtils.Instance.Clamp(num2, -1.0, 1.0)) * 57.295780181884766;
			double num4 = MathUtils.Instance.RotatorAxisInterpTo(num3, 0.0, (double)frameDeltaTime, (double)RollInterpolationSpeed);
			double num5 = (double)Math.Sign(value) * (num4 - num3);
			TmpRotator.Set(0f, 0f, (float)num5);
			TmpQuat2.Multiply(TmpRotator.Quaternion((Quat)null), TmpQuat3);
		}
		vehicleActorComponent?.SetActorRotation(TmpQuat3.Rotator((Rotator)null).ToUeRotator(), "TsAnsVehicleTurnByInput", sweep: true);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateVehicleTurnByInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter))
		{
			return false;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateVehicleTurnByInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "输入改变载具速度和旋转";
	}

	private bool KeepVelocity(TsBaseVehicle owner)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		if (!EnableMinSpeedFixUp)
		{
			return true;
		}
		VehicleMoveComponent vehicleMoveComponent = owner.VehicleActorComponent?.VehicleMoveComp;
		if (vehicleMoveComponent == null)
		{
			return false;
		}
		UKuroVehicleMovementComponent? vehicleMovement = vehicleMoveComponent.VehicleMovement;
		if (vehicleMovement != null && (int)vehicleMovement.MotorSubState == 3)
		{
			return KeepVelocityFromAir(owner);
		}
		return KeepVelocityFromGround(owner);
	}

	private bool KeepVelocityFromGround(TsBaseVehicle owner)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		VehicleActorComponent vehicleActorComponent = owner.VehicleActorComponent;
		if (vehicleActorComponent == null)
		{
			return false;
		}
		double num = Vector.DotProduct(vehicleActorComponent.ActorForwardProxy, vehicleActorComponent.ActorGravityDirectProxy);
		TmpVector1.DeepCopy(vehicleActorComponent.ActorForwardProxy);
		if (num > 0.0)
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(vehicleActorComponent, TmpVector1);
			TmpVector1.Normalize(9.99999993922529E-09);
		}
		TmpVector1.Multiply(Vector.DotProduct(vehicleActorComponent.ActorVelocityProxy, TmpVector1), TmpVector2);
		if (TmpVector2.SizeSquared() < (double)(MinSpeed * MinSpeed))
		{
			TmpVector1.Multiply((double)MinSpeed, TmpVector2);
		}
		vehicleActorComponent.VehicleMoveComp.SetForceSpeed((IVector)(object)TmpVector2);
		UKuroVehicleMovementComponent? vehicleMovement = vehicleActorComponent.VehicleMoveComp.VehicleMovement;
		if (vehicleMovement != null && (int)vehicleMovement.MotorSubState == 0)
		{
			vehicleActorComponent.VehicleMoveComp.SetMotorSubState((EMotorSubState)1, ESetMotorSubStateSource.AnimNotifyTurnByInput);
		}
		return true;
	}

	private bool KeepVelocityFromAir(TsBaseVehicle owner)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		VehicleActorComponent vehicleActorComponent = owner.VehicleActorComponent;
		if (vehicleActorComponent == null)
		{
			return false;
		}
		TmpVector1.DeepCopy(vehicleActorComponent.ActorForwardProxy);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(vehicleActorComponent, TmpVector1);
		TmpVector1.Normalize(9.99999993922529E-09);
		TmpVector1.Multiply(Vector.DotProduct(vehicleActorComponent.ActorVelocityProxy, TmpVector1), TmpVector2);
		if (TmpVector2.SizeSquared() < (double)(MinSpeed * MinSpeed))
		{
			TmpVector1.Multiply((double)MinSpeed, TmpVector2);
		}
		vehicleActorComponent.VehicleMoveComp.SetForceSpeed((IVector)(object)TmpVector2);
		UKuroVehicleMovementComponent? vehicleMovement = vehicleActorComponent.VehicleMoveComp.VehicleMovement;
		if (vehicleMovement != null && (int)vehicleMovement.MotorSubState == 0)
		{
			vehicleActorComponent.VehicleMoveComp.SetMotorSubState((EMotorSubState)3, ESetMotorSubStateSource.AnimNotifyTurnByInput);
		}
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateVehicleTurnByInput.TsAnimNotifyStateVehicleTurnByInput_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateVehicleTurnByInput()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateVehicleTurnByInput(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateVehicleTurnByInput(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
