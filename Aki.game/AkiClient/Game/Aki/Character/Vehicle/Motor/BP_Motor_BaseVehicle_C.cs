using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Vehicle.Motor.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor;

[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/BP_Motor_BaseVehicle.BP_Motor_BaseVehicle_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Motor_BaseVehicle_C : BP_BaseVehicle_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 224)]
	protected ref struct __GetConfigDataNameTagMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected ref struct __GetConfigDataByKeyName_FunctionParams
	{
		[FieldOffset(0)]
		public FName Name;

		[FieldOffset(16)]
		public byte Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/Vehicle/Motor/BP_Motor_BaseVehicle.BP_Motor_BaseVehicle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OtherCase5;

	internal static int __PropertyOffset_OtherCase4;

	internal static int __PropertyOffset_SphereForInteraction2;

	internal static int __PropertyOffset_SphereForInteraction;

	internal static int __PropertyOffset_CapsuleForTriggerAndBlock;

	internal static int __PropertyOffset_CapsuleForDither;

	internal static int __PropertyOffset_OtherCase3;

	internal static int __PropertyOffset_OtherCase2;

	internal static int __PropertyOffset_OtherCase1;

	internal static int __PropertyOffset_CapsuleForPhotograph;

	internal static int __PropertyOffset_技能表_用于加载_;

	internal static int __PropertyOffset_虚化碰撞NPC半径;

	internal static int __PropertyOffset_深度虚化值曲线;

	internal static int __PropertyOffset_NewVar_0;

	private static nint __测试增删配置_NativeFunctionPtr;

	private static nint __解锁最高速度_NativeFunctionPtr;

	private static nint __打开关闭Debug_NativeFunctionPtr;

	private static nint __解锁二段跳_蓄力跳_新退场技_NativeFunctionPtr;

	private static nint __刷新配置_NativeFunctionPtr;

	private static nint __GetConfigDataNameTagMap_NativeFunctionPtr;

	private static nint __GetConfigDataByKeyName_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	public unsafe USkeletalMeshComponent? OtherCase5
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase5));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase5), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? OtherCase4
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase4));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase4), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USphereComponent? SphereForInteraction2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USphereComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereForInteraction2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereForInteraction2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USphereComponent? SphereForInteraction
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USphereComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereForInteraction));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereForInteraction), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCapsuleComponent? CapsuleForTriggerAndBlock
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleForTriggerAndBlock));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleForTriggerAndBlock), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCapsuleComponent? CapsuleForDither
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleForDither));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleForDither), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? OtherCase3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? OtherCase2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? OtherCase1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OtherCase1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCapsuleComponent? CapsuleForPhotograph
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleForPhotograph));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleForPhotograph), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UDataTable? 技能表_用于加载_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_技能表_用于加载_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_技能表_用于加载_), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 虚化碰撞NPC半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_虚化碰撞NPC半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_虚化碰撞NPC半径) = value;
		}
	}

	public unsafe UCurveFloat? 深度虚化值曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_深度虚化值曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_深度虚化值曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool NewVar_0
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewVar_0);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewVar_0) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Vehicle/Motor/BP_Motor_BaseVehicle.BP_Motor_BaseVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Motor_BaseVehicle_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Motor_BaseVehicle_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 测试增删配置()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __测试增删配置_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 解锁最高速度()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __解锁最高速度_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 打开关闭Debug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __打开关闭Debug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 解锁二段跳_蓄力跳_新退场技()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __解锁二段跳_蓄力跳_新退场技_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 刷新配置()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __刷新配置_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetConfigDataNameTagMap(ref TMap<FName, FGameplayTag>? Result)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		__GetConfigDataNameTagMap_FunctionParams* ptr = (__GetConfigDataNameTagMap_FunctionParams*)(((long)stackalloc byte[239] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetConfigDataNameTagMap_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FGameplayTag>? obj = Result;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FGameplayTag>(obj, (nint)(&ptr->Result));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetConfigDataNameTagMap_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FGameplayTag>? obj2 = Result;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->Result));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetConfigDataNameTagMap_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetConfigDataByKeyName(FName Name, ref SMotorConfigs? Result)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		__GetConfigDataByKeyName_FunctionParams* ptr = (__GetConfigDataByKeyName_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetConfigDataByKeyName_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Name, Name);
		if ((UnrealScriptStructProxy)(object)Result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SMotorConfigs.StaticStruct(), (nint)(&ptr->Result), ((UnrealObject)Result).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetConfigDataByKeyName_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)Result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SMotorConfigs.StaticStruct(), ((UnrealObject)Result).NativePtr, (nint)(&ptr->Result), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetConfigDataByKeyName_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	protected BP_Motor_BaseVehicle_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
