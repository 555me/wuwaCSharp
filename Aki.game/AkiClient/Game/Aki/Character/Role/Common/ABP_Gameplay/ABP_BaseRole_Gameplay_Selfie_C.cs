using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common.ABP_Gameplay;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Selfie.ABP_BaseRole_Gameplay_Selfie_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseRole_Gameplay_Selfie_C : UKuroAnimInstanceRole, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Selfie.ABP_BaseRole_Gameplay_Selfie_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_ArmPitchAngle;

	internal static int __PropertyOffset_ArmPitchLimitMin;

	internal static int __PropertyOffset_ArmPitchLimitMax;

	internal static int __PropertyOffset_DeltaTimeX;

	internal static int __PropertyOffset_Kuro_Anim_Instance_Role;

	internal static int __PropertyOffset_MoveX;

	internal static int __PropertyOffset_MoveY;

	internal static int __PropertyOffset_BreathStrength;

	internal static int __PropertyOffset_PerformStrength;

	internal static int __PropertyOffset_SightDirectInSightBone;

	internal static int __PropertyOffset_UpAxisInSightBone;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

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

	public unsafe float ArmPitchAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmPitchAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmPitchAngle) = value;
		}
	}

	public unsafe float ArmPitchLimitMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmPitchLimitMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmPitchLimitMin) = value;
		}
	}

	public unsafe float ArmPitchLimitMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmPitchLimitMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmPitchLimitMax) = value;
		}
	}

	public unsafe float DeltaTimeX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTimeX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTimeX) = value;
		}
	}

	public unsafe UKuroAnimInstanceRole? Kuro_Anim_Instance_Role
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroAnimInstanceRole>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Kuro_Anim_Instance_Role));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Kuro_Anim_Instance_Role), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float MoveX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveX) = value;
		}
	}

	public unsafe float MoveY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveY) = value;
		}
	}

	public unsafe float BreathStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreathStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreathStrength) = value;
		}
	}

	public unsafe float PerformStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformStrength) = value;
		}
	}

	public unsafe FVector SightDirectInSightBone
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirectInSightBone));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirectInSightBone), value);
		}
	}

	public unsafe FVector UpAxisInSightBone
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpAxisInSightBone));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpAxisInSightBone), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Selfie.ABP_BaseRole_Gameplay_Selfie_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseRole_Gameplay_Selfie_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseRole_Gameplay_Selfie_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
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

	protected ABP_BaseRole_Gameplay_Selfie_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
