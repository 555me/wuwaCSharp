using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraDataInterfaceArrayFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UNiagaraDataInterfaceArrayFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraDataInterfaceArrayFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraDataInterfaceArrayFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraDataInterfaceArrayFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetNiagaraArrayVector4(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<FVector4>? ArrayData)
	{
		__SetNiagaraArrayVector4_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<FVector4>()).NativePtr);
	}

	public static void SetNiagaraArrayVector2D(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<FVector2D>? ArrayData)
	{
		__SetNiagaraArrayVector2D_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<FVector2D>()).NativePtr);
	}

	public static void SetNiagaraArrayVector(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<FVector>? ArrayData)
	{
		__SetNiagaraArrayVector_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<FVector>()).NativePtr);
	}

	public static void SetNiagaraArrayQuat(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<FQuat>? ArrayData)
	{
		__SetNiagaraArrayQuat_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<FQuat>()).NativePtr);
	}

	public static void SetNiagaraArrayInt32(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<int>? ArrayData)
	{
		__SetNiagaraArrayInt32_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<int>()).NativePtr);
	}

	public static void SetNiagaraArrayFloat(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<float>? ArrayData)
	{
		__SetNiagaraArrayFloat_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<float>()).NativePtr);
	}

	public static void SetNiagaraArrayColor(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<FLinearColor>? ArrayData)
	{
		__SetNiagaraArrayColor_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<FLinearColor>()).NativePtr);
	}

	public static void SetNiagaraArrayBool(UNiagaraComponent? NiagaraSystem, FName OverrideName, in TArray<bool>? ArrayData)
	{
		__SetNiagaraArrayBool_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName, (ArrayData ?? new TArray<bool>()).NativePtr);
	}

	public static TArray<FVector4> GetNiagaraArrayVector4(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<FVector4>(__GetNiagaraArrayVector4_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<FVector2D> GetNiagaraArrayVector2D(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<FVector2D>(__GetNiagaraArrayVector2D_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<FVector> GetNiagaraArrayVector(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<FVector>(__GetNiagaraArrayVector_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<FQuat> GetNiagaraArrayQuat(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<FQuat>(__GetNiagaraArrayQuat_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<int> GetNiagaraArrayInt32(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<int>(__GetNiagaraArrayInt32_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<float> GetNiagaraArrayFloat(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<float>(__GetNiagaraArrayFloat_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<FLinearColor> GetNiagaraArrayColor(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<FLinearColor>(__GetNiagaraArrayColor_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	public static TArray<bool> GetNiagaraArrayBool(UNiagaraComponent? NiagaraSystem, FName OverrideName)
	{
		return new TArray<bool>(__GetNiagaraArrayBool_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, OverrideName), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayVector4_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayVector2D_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayVector_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayQuat_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayInt32_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayFloat_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayColor_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraArrayBool_Internal(nint NiagaraSystem, FName OverrideName, nint ArrayData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayVector4_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayVector2D_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayVector_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayQuat_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayInt32_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayFloat_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayColor_Internal(nint NiagaraSystem, FName OverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraArrayBool_Internal(nint NiagaraSystem, FName OverrideName);

	static UNiagaraDataInterfaceArrayFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraDataInterfaceArrayFunctionLibrary");
	}

	protected UNiagaraDataInterfaceArrayFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
