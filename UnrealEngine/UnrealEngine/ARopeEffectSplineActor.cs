#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeEffectSplineActor")]
[UnrealStructLayout(1120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1120)]
public class ARopeEffectSplineActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetRopeNiagaraAsset_FunctionParams
	{
		[FieldOffset(0)]
		public nint NiagaraAsset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetTotalRopeCount_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSplineComponentByIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetRopeNiagaraComponentByIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllSplineComponents_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutSplines;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllRopeNiagaraComponents_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutNiagaras;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __BindNiagaraToRopeSplines_FunctionParams
	{
		[FieldOffset(0)]
		public nint NiagaraComp;

		[FieldOffset(8)]
		public int __Result;
	}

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

	private static nint __SetRopeNiagaraAsset_NativeFunctionPtr;

	private static nint __GetTotalRopeCount_NativeFunctionPtr;

	private static nint __GetSplineComponentByIndex_NativeFunctionPtr;

	private static nint __GetRopeNiagaraComponentByIndex_NativeFunctionPtr;

	private static nint __GetAllSplineComponents_NativeFunctionPtr;

	private static nint __GetAllRopeNiagaraComponents_NativeFunctionPtr;

	private static nint __BindNiagaraToRopeSplines_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void SetRopeNiagaraAsset(UNiagaraSystem? NiagaraAsset)
	{
		__SetRopeNiagaraAsset_FunctionParams* ptr = (__SetRopeNiagaraAsset_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetRopeNiagaraAsset_NativeFunctionPtr, ptr);
		ptr->NiagaraAsset = NiagaraAsset?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetRopeNiagaraAsset_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int GetTotalRopeCount()
	{
		__GetTotalRopeCount_FunctionParams* ptr = (__GetTotalRopeCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTotalRopeCount_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTotalRopeCount_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USplineComponent? GetSplineComponentByIndex(int Index)
	{
		__GetSplineComponentByIndex_FunctionParams* ptr = (__GetSplineComponentByIndex_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSplineComponentByIndex_NativeFunctionPtr, ptr);
		ptr->Index = Index;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSplineComponentByIndex_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USplineComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe UNiagaraComponent? GetRopeNiagaraComponentByIndex(int Index)
	{
		__GetRopeNiagaraComponentByIndex_FunctionParams* ptr = (__GetRopeNiagaraComponentByIndex_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRopeNiagaraComponentByIndex_NativeFunctionPtr, ptr);
		ptr->Index = Index;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRopeNiagaraComponentByIndex_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void GetAllSplineComponents(ref TArray<USplineComponent>? OutSplines)
	{
		__GetAllSplineComponents_FunctionParams* ptr = (__GetAllSplineComponents_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllSplineComponents_NativeFunctionPtr, ptr);
		TArray<USplineComponent>? obj = OutSplines;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutSplines));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllSplineComponents_NativeFunctionPtr, ptr);
		OutSplines?.MoveAssign((nint)(&ptr->OutSplines));
		UnrealReflectionUtils.DestroyStruct(__GetAllSplineComponents_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void GetAllRopeNiagaraComponents(ref TArray<UNiagaraComponent>? OutNiagaras)
	{
		__GetAllRopeNiagaraComponents_FunctionParams* ptr = (__GetAllRopeNiagaraComponents_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllRopeNiagaraComponents_NativeFunctionPtr, ptr);
		TArray<UNiagaraComponent>? obj = OutNiagaras;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutNiagaras));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllRopeNiagaraComponents_NativeFunctionPtr, ptr);
		OutNiagaras?.MoveAssign((nint)(&ptr->OutNiagaras));
		UnrealReflectionUtils.DestroyStruct(__GetAllRopeNiagaraComponents_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int BindNiagaraToRopeSplines(UNiagaraComponent? NiagaraComp)
	{
		__BindNiagaraToRopeSplines_FunctionParams* ptr = (__BindNiagaraToRopeSplines_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BindNiagaraToRopeSplines_NativeFunctionPtr, ptr);
		ptr->NiagaraComp = NiagaraComp?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __BindNiagaraToRopeSplines_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static ARopeEffectSplineActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeEffectSplineActor");
	}

	protected ARopeEffectSplineActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
