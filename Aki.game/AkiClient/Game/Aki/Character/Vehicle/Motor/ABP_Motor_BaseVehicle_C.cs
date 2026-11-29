using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor;

[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/ABP_Motor_BaseVehicle.ABP_Motor_BaseVehicle_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_Motor_BaseVehicle_C : UKuroAnimInstanceVehicle, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Vehicle/Motor/ABP_Motor_BaseVehicle.ABP_Motor_BaseVehicle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VehicleMove;

	internal static int __PropertyOffset_移动混合;

	internal static int __PropertyOffset_左右混合缓冲;

	internal static int __PropertyOffset_左右Mix一段缓冲;

	internal static int __PropertyOffset_左右Mix二段缓冲;

	internal static int __PropertyOffset_技能状态_定点钩索;

	internal static int __PropertyOffset_Target_Locations;

	private TMap<int, FVector>? _Target_Locations;

	internal static int __PropertyOffset_Wheel_Speeds;

	private TMap<int, float>? _Wheel_Speeds;

	internal static int __PropertyOffset_Wheel_Accels;

	private TMap<int, float>? _Wheel_Accels;

	internal static int __PropertyOffset_摩托运动状态;

	internal static int __PropertyOffset_状态_冲刺;

	internal static int __PropertyOffset_滑轨状态_滑轨移动中;

	internal static int __PropertyOffset_滑轨动作状态_子弹跳;

	internal static int __PropertyOffset_滑轨动作状态_滑行;

	internal static int __PropertyOffset_滑轨动作状态_翘车头;

	internal static int __PropertyOffset_状态_地面;

	internal static int __PropertyOffset_状态_漂移;

	internal static int __PropertyOffset_下落速度;

	internal static int __PropertyOffset_前进速度混合映射;

	internal static int __PropertyOffset_第一人称;

	internal static int __PropertyOffset_NeedSimulate;

	internal static int __PropertyOffset_状态_技能下落;

	internal static int __PropertyOffset_状态_滑翔;

	private static nint __更新移动占比_NativeFunctionPtr;

	private static nint __初始化Tag_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __OnComponentStart_NativeFunctionPtr;

	public unsafe UKuroVehicleMovementComponent? VehicleMove
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroVehicleMovementComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleMove));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleMove), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector2D 移动混合
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动混合));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动混合), value);
		}
	}

	public unsafe float 左右混合缓冲
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右混合缓冲);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右混合缓冲) = value;
		}
	}

	public unsafe float 左右Mix一段缓冲
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右Mix一段缓冲);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右Mix一段缓冲) = value;
		}
	}

	public unsafe float 左右Mix二段缓冲
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右Mix二段缓冲);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右Mix二段缓冲) = value;
		}
	}

	public unsafe bool 技能状态_定点钩索
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能状态_定点钩索);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能状态_定点钩索) = value;
		}
	}

	public TMap<int, FVector> Target_Locations
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Target_Locations ?? (_Target_Locations = new TMap<int, FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_Target_Locations, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FVector>(Target_Locations, value);
		}
	}

	public TMap<int, float> Wheel_Speeds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Wheel_Speeds ?? (_Wheel_Speeds = new TMap<int, float>(((UnrealObject)this).NativePtr + __PropertyOffset_Wheel_Speeds, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, float>(Wheel_Speeds, value);
		}
	}

	public TMap<int, float> Wheel_Accels
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Wheel_Accels ?? (_Wheel_Accels = new TMap<int, float>(((UnrealObject)this).NativePtr + __PropertyOffset_Wheel_Accels, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, float>(Wheel_Accels, value);
		}
	}

	public unsafe EMotorSubState 摩托运动状态
	{
		get
		{
			return (EMotorSubState)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_摩托运动状态));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_摩托运动状态) = (sbyte)(int)value;
		}
	}

	public unsafe bool 状态_冲刺
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_冲刺);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_冲刺) = value;
		}
	}

	public unsafe bool 滑轨状态_滑轨移动中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨状态_滑轨移动中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨状态_滑轨移动中) = value;
		}
	}

	public unsafe bool 滑轨动作状态_子弹跳
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动作状态_子弹跳);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动作状态_子弹跳) = value;
		}
	}

	public unsafe bool 滑轨动作状态_滑行
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动作状态_滑行);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动作状态_滑行) = value;
		}
	}

	public unsafe bool 滑轨动作状态_翘车头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动作状态_翘车头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动作状态_翘车头) = value;
		}
	}

	public unsafe bool 状态_地面
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面) = value;
		}
	}

	public unsafe bool 状态_漂移
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_漂移);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_漂移) = value;
		}
	}

	public unsafe float 下落速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_下落速度) = value;
		}
	}

	public unsafe UCurveFloat? 前进速度混合映射
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_前进速度混合映射));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_前进速度混合映射), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 第一人称
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_第一人称);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_第一人称) = value;
		}
	}

	public unsafe bool NeedSimulate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedSimulate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedSimulate) = value;
		}
	}

	public unsafe bool 状态_技能下落
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_技能下落);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_技能下落) = value;
		}
	}

	public unsafe bool 状态_滑翔
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑翔);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑翔) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Vehicle/Motor/ABP_Motor_BaseVehicle.ABP_Motor_BaseVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_Motor_BaseVehicle_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_Motor_BaseVehicle_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新移动占比()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新移动占比_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 初始化Tag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __初始化Tag_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe override void OnComponentStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnComponentStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	protected ABP_Motor_BaseVehicle_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
