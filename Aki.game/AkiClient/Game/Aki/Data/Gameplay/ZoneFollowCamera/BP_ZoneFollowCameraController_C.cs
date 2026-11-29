using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.ZoneFollowCamera;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/ZoneFollowCamera/BP_ZoneFollowCameraController.BP_ZoneFollowCameraController_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ZoneFollowCameraController_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 624)]
	protected ref struct __PackageCameraConfig_FunctionParams
	{
		[FieldOffset(0)]
		public byte Configs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 496)]
	protected ref struct __ComputeTargetPosition_FunctionParams
	{
		[FieldOffset(0)]
		public byte ZoneIndexs;

		[FieldOffset(16)]
		public FVector RoleWorldPos;

		[FieldOffset(28)]
		public FVector OutPosition;

		[FieldOffset(40)]
		public FRotator OutRotation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 224)]
	protected ref struct __FindActiveZone_FunctionParams
	{
		[FieldOffset(0)]
		public FVector WorldPos;

		[FieldOffset(16)]
		public byte ZoneIndexs;

		[FieldOffset(32)]
		public bool bFound;
	}

	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/ZoneFollowCamera/BP_ZoneFollowCameraController.BP_ZoneFollowCameraController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sphere;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_预览相机;

	internal static int __PropertyOffset_过渡速度;

	internal static int __PropertyOffset_TargetCameraPos;

	internal static int __PropertyOffset_TargetCameraRot;

	internal static int __PropertyOffset_IsActive;

	internal static int __PropertyOffset_默认相机FOV;

	internal static int __PropertyOffset_默认相机偏移;

	internal static int __PropertyOffset_默认相机旋转;

	private static nint __PackageCameraConfig_NativeFunctionPtr;

	private static nint __ComputeTargetPosition_NativeFunctionPtr;

	private static nint __FindActiveZone_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? Sphere
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ACameraActor? 预览相机
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACameraActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_预览相机));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_预览相机), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 过渡速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_过渡速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_过渡速度) = value;
		}
	}

	public unsafe FVector TargetCameraPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetCameraPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetCameraPos), value);
		}
	}

	public unsafe FRotator TargetCameraRot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetCameraRot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetCameraRot), value);
		}
	}

	public unsafe bool IsActive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsActive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsActive) = value;
		}
	}

	public unsafe float 默认相机FOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认相机FOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认相机FOV) = value;
		}
	}

	public unsafe FVector 默认相机偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认相机偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认相机偏移), value);
		}
	}

	public unsafe FRotator 默认相机旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认相机旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_默认相机旋转), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/ZoneFollowCamera/BP_ZoneFollowCameraController.BP_ZoneFollowCameraController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ZoneFollowCameraController_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ZoneFollowCameraController_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void PackageCameraConfig(ref SZoneFollowCameraSettings? Configs)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		__PackageCameraConfig_FunctionParams* ptr = (__PackageCameraConfig_FunctionParams*)(((long)stackalloc byte[639] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PackageCameraConfig_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Configs != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SZoneFollowCameraSettings.StaticStruct(), (nint)(&ptr->Configs), ((UnrealObject)Configs).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PackageCameraConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)Configs != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SZoneFollowCameraSettings.StaticStruct(), ((UnrealObject)Configs).NativePtr, (nint)(&ptr->Configs), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__PackageCameraConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void ComputeTargetPosition(ref TArray<int>? ZoneIndexs, FVector RoleWorldPos, ref FVector OutPosition, ref FRotator OutRotation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		__ComputeTargetPosition_FunctionParams* ptr = (__ComputeTargetPosition_FunctionParams*)(((long)stackalloc byte[511] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ComputeTargetPosition_NativeFunctionPtr), (void*)ptr, 1);
		TArray<int>? obj = ZoneIndexs;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<int>(obj, (nint)(&ptr->ZoneIndexs));
		}
		Unsafe.Write(&ptr->RoleWorldPos, RoleWorldPos);
		Unsafe.Write(&ptr->OutPosition, OutPosition);
		Unsafe.Write(&ptr->OutRotation, OutRotation);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ComputeTargetPosition_NativeFunctionPtr, (void*)ptr);
		TArray<int>? obj2 = ZoneIndexs;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->ZoneIndexs));
		}
		OutPosition = ptr->OutPosition;
		OutRotation = ptr->OutRotation;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__ComputeTargetPosition_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void FindActiveZone(FVector WorldPos, ref TArray<int>? ZoneIndexs, ref bool bFound)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		__FindActiveZone_FunctionParams* ptr = (__FindActiveZone_FunctionParams*)(((long)stackalloc byte[239] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__FindActiveZone_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->WorldPos, WorldPos);
		TArray<int>? obj = ZoneIndexs;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<int>(obj, (nint)(&ptr->ZoneIndexs));
		}
		ptr->bFound = bFound;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __FindActiveZone_NativeFunctionPtr, (void*)ptr);
		TArray<int>? obj2 = ZoneIndexs;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->ZoneIndexs));
		}
		bFound = ptr->bFound;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__FindActiveZone_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	protected BP_ZoneFollowCameraController_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
