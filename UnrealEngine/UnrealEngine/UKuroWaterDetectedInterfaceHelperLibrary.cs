using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayInterface.KuroWaterDetectedInterfaceHelperLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroWaterDetectedInterfaceHelperLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplayInterface.KuroWaterDetectedInterfaceHelperLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroWaterDetectedInterfaceHelperLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroWaterDetectedInterfaceHelperLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void Execute_BroadcastWaterDetectedTick(UObject? Object, float DeltaTime, float WaterSurface, FVector Location)
	{
		__Execute_BroadcastWaterDetectedTick_Internal(Object?.NativePtr ?? IntPtr.Zero, DeltaTime, WaterSurface, Location);
	}

	public static void Execute_BroadcastWaterDetectedStart(UObject? Object)
	{
		__Execute_BroadcastWaterDetectedStart_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	public static void Execute_BroadcastWaterDetectedEnd(UObject? Object)
	{
		__Execute_BroadcastWaterDetectedEnd_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Execute_BroadcastWaterDetectedTick_Internal(nint Object, float DeltaTime, float WaterSurface, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Execute_BroadcastWaterDetectedStart_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Execute_BroadcastWaterDetectedEnd_Internal(nint Object);

	static UKuroWaterDetectedInterfaceHelperLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplayInterface.KuroWaterDetectedInterfaceHelperLibrary");
	}

	protected UKuroWaterDetectedInterfaceHelperLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
