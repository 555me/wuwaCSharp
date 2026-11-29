#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeEffectSplineActor")]
[UnrealStructLayout(1120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1120)]
public class ARopeEffectSplineActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.RopeEffectSplineActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RopeRootComponent;

	internal static int __PropertyOffset_SplineComponents;

	private TArray<USplineComponent>? _SplineComponents;

	internal static int __PropertyOffset_NiagaraComponents;

	private TArray<UNiagaraComponent>? _NiagaraComponents;

	internal static int __PropertyOffset_TargetSkeletalMeshComponent;

	internal static int __PropertyOffset_ConfigDataAsset;

	public unsafe USplineComponent? RopeRootComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_RopeRootComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RopeRootComponent), value);
		}
	}

	public TArray<USplineComponent> SplineComponents
	{
		get
		{
			FastCheckIsValid();
			return _SplineComponents ?? (_SplineComponents = new TArray<USplineComponent>(NativePtr + __PropertyOffset_SplineComponents, this));
		}
		set
		{
			SplineComponents.CopyAssign(value);
		}
	}

	public TArray<UNiagaraComponent> NiagaraComponents
	{
		get
		{
			FastCheckIsValid();
			return _NiagaraComponents ?? (_NiagaraComponents = new TArray<UNiagaraComponent>(NativePtr + __PropertyOffset_NiagaraComponents, this));
		}
		set
		{
			NiagaraComponents.CopyAssign(value);
		}
	}

	public unsafe TWeakObjectPtr<USkeletalMeshComponent> TargetSkeletalMeshComponent
	{
		get
		{
			return *(TWeakObjectPtr<USkeletalMeshComponent>*)(NativePtr + __PropertyOffset_TargetSkeletalMeshComponent);
		}
		set
		{
			*(TWeakObjectPtr<USkeletalMeshComponent>*)(NativePtr + __PropertyOffset_TargetSkeletalMeshComponent) = value;
		}
	}

	public unsafe URopeEffectDataAsset? ConfigDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<URopeEffectDataAsset>((void**)(NativePtr + __PropertyOffset_ConfigDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConfigDataAsset), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ARopeEffectSplineActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ARopeEffectSplineActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetRopeNiagaraAsset(UNiagaraSystem? NiagaraAsset)
	{
		__SetRopeNiagaraAsset_Internal(NativePtr, NiagaraAsset?.NativePtr ?? IntPtr.Zero);
	}

	public int GetTotalRopeCount()
	{
		return __GetTotalRopeCount_Internal(NativePtr);
	}

	public USplineComponent? GetSplineComponentByIndex(int Index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USplineComponent>(__GetSplineComponentByIndex_Internal(NativePtr, Index));
	}

	public UNiagaraComponent? GetRopeNiagaraComponentByIndex(int Index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraComponent>(__GetRopeNiagaraComponentByIndex_Internal(NativePtr, Index));
	}

	public void GetAllSplineComponents(ref TArray<USplineComponent>? OutSplines)
	{
		__GetAllSplineComponents_Internal(NativePtr, (OutSplines ?? new TArray<USplineComponent>()).NativePtr);
	}

	public void GetAllRopeNiagaraComponents(ref TArray<UNiagaraComponent>? OutNiagaras)
	{
		__GetAllRopeNiagaraComponents_Internal(NativePtr, (OutNiagaras ?? new TArray<UNiagaraComponent>()).NativePtr);
	}

	public int BindNiagaraToRopeSplines(UNiagaraComponent? NiagaraComp)
	{
		return __BindNiagaraToRopeSplines_Internal(NativePtr, NiagaraComp?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRopeNiagaraAsset_Internal(nint @this, nint NiagaraAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetTotalRopeCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSplineComponentByIndex_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRopeNiagaraComponentByIndex_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllSplineComponents_Internal(nint @this, nint OutSplines);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllRopeNiagaraComponents_Internal(nint @this, nint OutNiagaras);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __BindNiagaraToRopeSplines_Internal(nint @this, nint NiagaraComp);

	static ARopeEffectSplineActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeEffectSplineActor");
	}

	protected ARopeEffectSplineActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
