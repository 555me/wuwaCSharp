using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrashCollection.KuroCrashCollectionControllerLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroCrashCollectionControllerLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCrashCollection.KuroCrashCollectionControllerLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCrashCollectionControllerLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCrashCollectionControllerLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UpdateMainCharacter(ACharacter? Character)
	{
		__UpdateMainCharacter_Internal(Character?.NativePtr ?? IntPtr.Zero);
	}

	public static void Initialize(UWorld? World, FName InActorLocationName, FName InActorRotationName, FName InCameraLocationName, FName InCameraRotationName, FName InWorldName)
	{
		__Initialize_Internal(World?.NativePtr ?? IntPtr.Zero, InActorLocationName, InActorRotationName, InCameraLocationName, InCameraRotationName, InWorldName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateMainCharacter_Internal(nint Character);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint World, FName InActorLocationName, FName InActorRotationName, FName InCameraLocationName, FName InCameraRotationName, FName InWorldName);

	static UKuroCrashCollectionControllerLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrashCollection.KuroCrashCollectionControllerLibrary");
	}

	protected UKuroCrashCollectionControllerLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
