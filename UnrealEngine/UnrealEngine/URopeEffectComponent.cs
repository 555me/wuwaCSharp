using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeEffectComponent")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class URopeEffectComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.RopeEffectComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RopeDataAsset;

	internal static int __PropertyOffset_bAutoFindSkeletalMesh;

	internal static int __PropertyOffset_TargetSkeletalMeshComponent;

	internal static int __PropertyOffset_CachedSkeletalMeshComponent;

	internal static int __PropertyOffset_RopeSplineActor;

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

	public void SetSkeletalMeshComponent(USkeletalMeshComponent? SkeletalMeshComp)
	{
		__SetSkeletalMeshComponent_Internal(NativePtr, SkeletalMeshComp?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsRopeValid()
	{
		return __IsRopeValid_Internal(NativePtr);
	}

	public USkeletalMeshComponent? GetSkeletalMeshComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetSkeletalMeshComponent_Internal(NativePtr));
	}

	public ARopeEffectSplineActor? GetRopeActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ARopeEffectSplineActor>(__GetRopeActor_Internal(NativePtr));
	}

	public bool GenerateSlicedRopes()
	{
		return __GenerateSlicedRopes_Internal(NativePtr);
	}

	public void DestroyRope()
	{
		__DestroyRope_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMeshComponent_Internal(nint @this, nint SkeletalMeshComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRopeValid_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSkeletalMeshComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRopeActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GenerateSlicedRopes_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyRope_Internal(nint @this);

	static URopeEffectComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeEffectComponent");
	}

	protected URopeEffectComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
