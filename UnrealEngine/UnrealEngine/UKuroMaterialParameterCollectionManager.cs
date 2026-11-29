using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialParameterCollectionManager")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UKuroMaterialParameterCollectionManager : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialParameterCollectionManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMaterialParameterCollectionManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMaterialParameterCollectionManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetVectorParameterValueTimeCurve(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, FLinearColor ParameterValueTarget, FLinearColor ParameterValueStart, float Duration, UWorld? World, bool UseStartVal)
	{
		__SetVectorParameterValueTimeCurve_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, ParameterValueTarget, ParameterValueStart, Duration, World?.NativePtr ?? IntPtr.Zero, UseStartVal);
	}

	public static void SetScalarParameterValueTimeCurve(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, float ParameterValueTarget, float ParameterValueStart, float Duration, UWorld? World, bool UseStartVal)
	{
		__SetScalarParameterValueTimeCurve_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, ParameterValueTarget, ParameterValueStart, Duration, World?.NativePtr ?? IntPtr.Zero, UseStartVal);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorParameterValueTimeCurve_Internal(nint WorldContextObject, nint Collection, FName ParameterName, FLinearColor ParameterValueTarget, FLinearColor ParameterValueStart, float Duration, nint World, bool UseStartVal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScalarParameterValueTimeCurve_Internal(nint WorldContextObject, nint Collection, FName ParameterName, float ParameterValueTarget, float ParameterValueStart, float Duration, nint World, bool UseStartVal);

	static UKuroMaterialParameterCollectionManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialParameterCollectionManager");
	}

	protected UKuroMaterialParameterCollectionManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
