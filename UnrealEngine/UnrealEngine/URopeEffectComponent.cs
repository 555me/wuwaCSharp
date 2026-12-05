using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeEffectComponent")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class URopeEffectComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetSkeletalMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint SkeletalMeshComp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsRopeValid_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSkeletalMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetRopeActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GenerateSlicedRopes_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroRopeEffect.RopeEffectComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RopeDataAsset;

	internal static int __PropertyOffset_bAutoFindSkeletalMesh;

	internal static int __PropertyOffset_TargetSkeletalMeshComponent;

	internal static int __PropertyOffset_CachedSkeletalMeshComponent;

	internal static int __PropertyOffset_RopeSplineActor;

	private static nint __SetSkeletalMeshComponent_NativeFunctionPtr;

	private static nint __IsRopeValid_NativeFunctionPtr;

	private static nint __GetSkeletalMeshComponent_NativeFunctionPtr;

	private static nint __GetRopeActor_NativeFunctionPtr;

	private static nint __GenerateSlicedRopes_NativeFunctionPtr;

	private static nint __DestroyRope_NativeFunctionPtr;

	public unsafe URopeEffectDataAsset? RopeDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<URopeEffectDataAsset>((void**)(NativePtr + __PropertyOffset_RopeDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RopeDataAsset), value);
		}
	}

	public unsafe bool bAutoFindSkeletalMesh
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoFindSkeletalMesh);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoFindSkeletalMesh) = value;
		}
	}

	public unsafe USkeletalMeshComponent? TargetSkeletalMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_TargetSkeletalMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetSkeletalMeshComponent), value);
		}
	}

	public unsafe TWeakObjectPtr<USkeletalMeshComponent> CachedSkeletalMeshComponent
	{
		get
		{
			return *(TWeakObjectPtr<USkeletalMeshComponent>*)(NativePtr + __PropertyOffset_CachedSkeletalMeshComponent);
		}
		set
		{
			*(TWeakObjectPtr<USkeletalMeshComponent>*)(NativePtr + __PropertyOffset_CachedSkeletalMeshComponent) = value;
		}
	}

	public unsafe ARopeEffectSplineActor? RopeSplineActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ARopeEffectSplineActor>((void**)(NativePtr + __PropertyOffset_RopeSplineActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RopeSplineActor), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URopeEffectComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URopeEffectComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetSkeletalMeshComponent(USkeletalMeshComponent? SkeletalMeshComp)
	{
		__SetSkeletalMeshComponent_FunctionParams* ptr = (__SetSkeletalMeshComponent_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSkeletalMeshComponent_NativeFunctionPtr, ptr);
		ptr->SkeletalMeshComp = SkeletalMeshComp?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetSkeletalMeshComponent_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool IsRopeValid()
	{
		__IsRopeValid_FunctionParams* ptr = (__IsRopeValid_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsRopeValid_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsRopeValid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USkeletalMeshComponent? GetSkeletalMeshComponent()
	{
		__GetSkeletalMeshComponent_FunctionParams* ptr = (__GetSkeletalMeshComponent_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSkeletalMeshComponent_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSkeletalMeshComponent_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe ARopeEffectSplineActor? GetRopeActor()
	{
		__GetRopeActor_FunctionParams* ptr = (__GetRopeActor_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRopeActor_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRopeActor_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ARopeEffectSplineActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe bool GenerateSlicedRopes()
	{
		__GenerateSlicedRopes_FunctionParams* ptr = (__GenerateSlicedRopes_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GenerateSlicedRopes_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GenerateSlicedRopes_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void DestroyRope()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __DestroyRope_NativeFunctionPtr, null);
	}

	static URopeEffectComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeEffectComponent");
	}

	protected URopeEffectComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
