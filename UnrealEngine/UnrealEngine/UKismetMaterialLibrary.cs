using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetMaterialLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetMaterialLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KismetMaterialLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetMaterialLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetMaterialLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetVectorParameterValue(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, in FLinearColor ParameterValue)
	{
		__SetVectorParameterValue_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, in ParameterValue);
	}

	public static void SetScalarParameterValue(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, float ParameterValue)
	{
		__SetScalarParameterValue_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, ParameterValue);
	}

	public static void SetMPCVectorParameterValue(UMaterialParameterCollection? Collection, FName ParameterName, in FLinearColor ParameterValue)
	{
		__SetMPCVectorParameterValue_Internal(Collection?.NativePtr ?? IntPtr.Zero, ParameterName, in ParameterValue);
	}

	public static FLinearColor GetVectorParameterValue(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName)
	{
		return __GetVectorParameterValue_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName);
	}

	public static float GetScalarParameterValue(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName)
	{
		return __GetScalarParameterValue_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName);
	}

	public static FLinearColor GetMPCVectorParameterValue(UMaterialParameterCollection? Collection, FName ParameterName)
	{
		return __GetMPCVectorParameterValue_Internal(Collection?.NativePtr ?? IntPtr.Zero, ParameterName);
	}

	public static UMaterialInstanceDynamic? CreateDynamicMaterialInstance(UObject? WorldContextObject, UMaterialInterface? Parent, FName OptionalName = default(FName), EMIDCreationFlags CreationFlags = EMIDCreationFlags.None)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__CreateDynamicMaterialInstance_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero, OptionalName, CreationFlags));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorParameterValue_Internal(nint WorldContextObject, nint Collection, FName ParameterName, in FLinearColor ParameterValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScalarParameterValue_Internal(nint WorldContextObject, nint Collection, FName ParameterName, float ParameterValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMPCVectorParameterValue_Internal(nint Collection, FName ParameterName, in FLinearColor ParameterValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetVectorParameterValue_Internal(nint WorldContextObject, nint Collection, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetScalarParameterValue_Internal(nint WorldContextObject, nint Collection, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetMPCVectorParameterValue_Internal(nint Collection, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateDynamicMaterialInstance_Internal(nint WorldContextObject, nint Parent, FName OptionalName, EMIDCreationFlags CreationFlags);

	static UKismetMaterialLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetMaterialLibrary");
	}

	protected UKismetMaterialLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
