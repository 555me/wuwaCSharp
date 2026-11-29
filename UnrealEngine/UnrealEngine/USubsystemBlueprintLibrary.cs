using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SubsystemBlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class USubsystemBlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SubsystemBlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USubsystemBlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USubsystemBlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UWorldSubsystem? GetWorldSubsystem(UObject? ContextObject, TSubclassOf<UWorldSubsystem> Class)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorldSubsystem>(__GetWorldSubsystem_Internal(ContextObject?.NativePtr ?? IntPtr.Zero, Class._NativePtr));
	}

	public static UGameInstanceSubsystem? GetGameInstanceSubsystem(UObject? ContextObject, TSubclassOf<UGameInstanceSubsystem> Class)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameInstanceSubsystem>(__GetGameInstanceSubsystem_Internal(ContextObject?.NativePtr ?? IntPtr.Zero, Class._NativePtr));
	}

	public static UEngineSubsystem? GetEngineSubsystem(TSubclassOf<UEngineSubsystem> Class)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UEngineSubsystem>(__GetEngineSubsystem_Internal(Class._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWorldSubsystem_Internal(nint ContextObject, nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameInstanceSubsystem_Internal(nint ContextObject, nint Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEngineSubsystem_Internal(nint Class);

	static USubsystemBlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SubsystemBlueprintLibrary");
	}

	protected USubsystemBlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
