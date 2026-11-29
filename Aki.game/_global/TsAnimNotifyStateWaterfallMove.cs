using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateWaterfallMove.TsAnimNotifyStateWaterfallMove_C")]
public class TsAnimNotifyStateWaterfallMove : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateWaterfallMove.TsAnimNotifyStateWaterfallMove_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateWaterfallMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		if (!(owner is TsBaseVehicle))
		{
			return false;
		}
		VehicleActorComponent? vehicleActorComponent = (owner as TsBaseVehicle).VehicleActorComponent;
		Entity val = ((vehicleActorComponent != null) ? ((EntityComponent)vehicleActorComponent).Entity : null);
		GongduolaPerformComponent performComp = ((val != null) ? val.GetComponent<GongduolaPerformComponent>() : null);
		GongduolaPerformComponent gongduolaPerformComponent = performComp;
		if (gongduolaPerformComponent == null || !gongduolaPerformComponent.IsWaterfallMove)
		{
			return false;
		}
		VehicleTagComponent obj = ((val != null) ? val.GetComponent<VehicleTagComponent>() : null);
		obj?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑.攀瀑一阶段"]);
		obj?.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑.攀瀑二阶段"]);
		((val != null) ? val.GetComponent<VehicleAnimationComponent>() : null)?.ConsumeRootMotion();
		performComp.WaterfallHideVehicleAndPassenger(isHide: true, "贡多拉攀瀑入水");
		Rotator val2 = Rotator.Create();
		performComp.WaterfallDirect.Rotation((IRotator)(object)val2);
		if (!performComp.IsWaterfallDynamicGravity)
		{
			((val != null) ? val.GetComponent<VehicleActorComponent>() : null).SetActorRotation(val2.ToUeRotator(), "攀瀑进入二阶段设置旋转", sweep: false);
		}
		((val != null) ? val.GetComponent<VehicleMoveComponent>() : null).MoveAlongPath(new IMoveVehicleConfig
		{
			SplineId = performComp.WaterfallSplineId,
			SimulateRotation = false,
			NeedSync = false,
			DynamicGravity = performComp.IsWaterfallDynamicGravity,
			OnMoveEndHandle = (bool result) =>
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", (owner as TsBaseVehicle).VehicleActorComponent?.CreatureData.GetPbDataId());
				buffer2[1] = ("SplineId", performComp.WaterfallSplineId);
				buffer2[2] = ("Result", result);
				instance2.Info((ELogModule)246, (ELogAuthor)51, "贡多拉攀瀑样条移动结束", (ReadOnlySpan<(string, object)>)buffer2);
				if (!result)
				{
					performComp?.ForceEndWaterfallMove();
				}
				else
				{
					performComp?.OnWaterfallMoveBeginEnd();
				}
			}
		});
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", (owner as TsBaseVehicle).VehicleActorComponent?.CreatureData.GetPbDataId());
		buffer[1] = ("SplineId", performComp.WaterfallSplineId);
		buffer[2] = ("Passengers", performComp.PassengerInfoMap);
		instance.Info((ELogModule)246, (ELogAuthor)51, "贡多拉攀瀑进入二阶段", (ReadOnlySpan<(string, object)>)buffer);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateWaterfallMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		if (!(owner is TsBaseVehicle))
		{
			return false;
		}
		VehicleActorComponent? vehicleActorComponent = (owner as TsBaseVehicle).VehicleActorComponent;
		Entity obj = ((vehicleActorComponent != null) ? ((EntityComponent)vehicleActorComponent).Entity : null);
		GongduolaPerformComponent gongduolaPerformComponent = ((obj != null) ? obj.GetComponent<GongduolaPerformComponent>() : null);
		if (gongduolaPerformComponent == null || !gongduolaPerformComponent.IsWaterfallMove)
		{
			return false;
		}
		gongduolaPerformComponent.EndWaterfallMove();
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateWaterfallMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "贡多拉攀瀑";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateWaterfallMove.TsAnimNotifyStateWaterfallMove_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateWaterfallMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateWaterfallMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateWaterfallMove(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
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
