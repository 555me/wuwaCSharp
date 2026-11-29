using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor.Diy.HeadLight.Common.Component;

[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/Diy/HeadLight/Common/Component/BP_MotorExtraComponent.BP_MotorExtraComponent_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MotorExtraComponent_C : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __AddAllMotorExtraComponent_Func_FunctionParams
	{
		[FieldOffset(0)]
		public nint MotorSetupDA;

		[FieldOffset(8)]
		public nint MotorActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 384)]
	protected ref struct __SetupVolumeLight_Func_FunctionParams
	{
		[FieldOffset(0)]
		public nint MotorSetupDA;

		[FieldOffset(8)]
		public nint MotorActor;

		[FieldOffset(16)]
		public nint MotorSkeletalMeshActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 384)]
	protected ref struct __SetupSceneLensflare_Func_FunctionParams
	{
		[FieldOffset(0)]
		public nint MotorSetupDA;

		[FieldOffset(8)]
		public nint MotorActor;

		[FieldOffset(16)]
		public nint MotorSkeletalMeshActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 384)]
	protected ref struct __SetupAoDecal_Func_FunctionParams
	{
		[FieldOffset(0)]
		public nint MotorSetupDA;

		[FieldOffset(8)]
		public nint MotorActor;

		[FieldOffset(16)]
		public nint MotorSkeletalMeshActor;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Vehicle/Motor/Diy/HeadLight/Common/Component/BP_MotorExtraComponent.BP_MotorExtraComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaterialControllerComp;

	internal static int __PropertyOffset_MotorActor;

	internal static int __PropertyOffset_DecalActor;

	private static nint __DisplayAllMotorExtraComponent_Func_NativeFunctionPtr;

	private static nint __HiddenAllMotorExtraComponent_Func_NativeFunctionPtr;

	private static nint __RemoveAllMotorExtraComponent_Func_NativeFunctionPtr;

	private static nint __AddAllMotorExtraComponent_Func_NativeFunctionPtr;

	private static nint __SetupVolumeLight_Func_NativeFunctionPtr;

	private static nint __SetupSceneLensflare_Func_NativeFunctionPtr;

	private static nint __SetupAoDecal_Func_NativeFunctionPtr;

	public unsafe UKuroMaterialControllerComponent? MaterialControllerComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialControllerComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialControllerComp), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? MotorActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MotorActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MotorActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ADecalActor? DecalActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ADecalActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalActor), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Vehicle/Motor/Diy/HeadLight/Common/Component/BP_MotorExtraComponent.BP_MotorExtraComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_MotorExtraComponent_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MotorExtraComponent_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void DisplayAllMotorExtraComponent_Func()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DisplayAllMotorExtraComponent_Func_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HiddenAllMotorExtraComponent_Func()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HiddenAllMotorExtraComponent_Func_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveAllMotorExtraComponent_Func()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveAllMotorExtraComponent_Func_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AddAllMotorExtraComponent_Func(UObject? MotorSetupDA, AActor? MotorActor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AddAllMotorExtraComponent_Func_FunctionParams* ptr = (__AddAllMotorExtraComponent_Func_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddAllMotorExtraComponent_Func_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MotorSetupDA = ((MotorSetupDA != null) ? ((UnrealObject)MotorSetupDA).NativePtr : IntPtr.Zero);
		ptr->MotorActor = ((MotorActor != null) ? ((UnrealObject)MotorActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddAllMotorExtraComponent_Func_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupVolumeLight_Func(PD_MotorExtraComponentData_C? MotorSetupDA, AActor? MotorActor, USkeletalMeshComponent? MotorSkeletalMeshActor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SetupVolumeLight_Func_FunctionParams* ptr = (__SetupVolumeLight_Func_FunctionParams*)(((long)stackalloc byte[399] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupVolumeLight_Func_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MotorSetupDA = ((MotorSetupDA != null) ? ((UnrealObject)MotorSetupDA).NativePtr : IntPtr.Zero);
		ptr->MotorActor = ((MotorActor != null) ? ((UnrealObject)MotorActor).NativePtr : IntPtr.Zero);
		ptr->MotorSkeletalMeshActor = ((MotorSkeletalMeshActor != null) ? ((UnrealObject)MotorSkeletalMeshActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupVolumeLight_Func_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupSceneLensflare_Func(PD_MotorExtraComponentData_C? MotorSetupDA, AActor? MotorActor, USkeletalMeshComponent? MotorSkeletalMeshActor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SetupSceneLensflare_Func_FunctionParams* ptr = (__SetupSceneLensflare_Func_FunctionParams*)(((long)stackalloc byte[399] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupSceneLensflare_Func_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MotorSetupDA = ((MotorSetupDA != null) ? ((UnrealObject)MotorSetupDA).NativePtr : IntPtr.Zero);
		ptr->MotorActor = ((MotorActor != null) ? ((UnrealObject)MotorActor).NativePtr : IntPtr.Zero);
		ptr->MotorSkeletalMeshActor = ((MotorSkeletalMeshActor != null) ? ((UnrealObject)MotorSkeletalMeshActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupSceneLensflare_Func_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupAoDecal_Func(PD_MotorExtraComponentData_C? MotorSetupDA, AActor? MotorActor, USkeletalMeshComponent? MotorSkeletalMeshActor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SetupAoDecal_Func_FunctionParams* ptr = (__SetupAoDecal_Func_FunctionParams*)(((long)stackalloc byte[399] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupAoDecal_Func_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MotorSetupDA = ((MotorSetupDA != null) ? ((UnrealObject)MotorSetupDA).NativePtr : IntPtr.Zero);
		ptr->MotorActor = ((MotorActor != null) ? ((UnrealObject)MotorActor).NativePtr : IntPtr.Zero);
		ptr->MotorSkeletalMeshActor = ((MotorSkeletalMeshActor != null) ? ((UnrealObject)MotorSkeletalMeshActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupAoDecal_Func_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_MotorExtraComponent_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
