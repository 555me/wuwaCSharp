using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common.ABP_Gameplay;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Motor.ABP_BaseRole_Gameplay_Motor_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseRole_Gameplay_Motor_C : UKuroAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 84)]
	protected ref struct __去掉HitNormal的Down_FunctionParams
	{
		[FieldOffset(0)]
		public FVector HitNormal;

		[FieldOffset(12)]
		public FVector Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 496)]
	protected ref struct __计算碰撞反馈_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 696)]
	protected ref struct __SetVehicle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Motor.ABP_BaseRole_Gameplay_Motor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VehicleEntityId;

	internal static int __PropertyOffset_撞击混合;

	private TArray<float>? _撞击混合;

	internal static int __PropertyOffset_撞击倒计时;

	internal static int __PropertyOffset_Vehicle;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_禁用碰撞;

	private static nint __去掉HitNormal的Down_NativeFunctionPtr;

	private static nint __计算碰撞反馈_NativeFunctionPtr;

	private static nint __SetVehicle_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	public unsafe int VehicleEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleEntityId) = value;
		}
	}

	public TArray<float> 撞击混合
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _撞击混合 ?? (_撞击混合 = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_撞击混合, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(撞击混合, value);
		}
	}

	public unsafe float 撞击倒计时
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_撞击倒计时);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_撞击倒计时) = value;
		}
	}

	public unsafe AActor? Vehicle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Vehicle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Vehicle), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TsBaseCharacter? 角色蓝图
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 禁用碰撞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁用碰撞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁用碰撞) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Motor.ABP_BaseRole_Gameplay_Motor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseRole_Gameplay_Motor_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseRole_Gameplay_Motor_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 去掉HitNormal的Down(FVector HitNormal, ref FVector Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		__去掉HitNormal的Down_FunctionParams* ptr = (__去掉HitNormal的Down_FunctionParams*)(((long)stackalloc byte[99] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__去掉HitNormal的Down_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->HitNormal, HitNormal);
		Unsafe.Write(&ptr->Result, Result);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __去掉HitNormal的Down_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算碰撞反馈(float DeltaTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__计算碰撞反馈_FunctionParams* ptr = (__计算碰撞反馈_FunctionParams*)(((long)stackalloc byte[511] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__计算碰撞反馈_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算碰撞反馈_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetVehicle(int entityId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SetVehicle_FunctionParams* ptr = (__SetVehicle_FunctionParams*)(((long)stackalloc byte[711] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetVehicle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetVehicle_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintInitializeAnimation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintInitializeAnimation_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	protected ABP_BaseRole_Gameplay_Motor_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
