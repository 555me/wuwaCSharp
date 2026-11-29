using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMechanismSequenceRuntime.KuroMechanismTimelineSubsystem")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class UKuroMechanismTimelineSubsystem : UGameInstanceSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMechanismSequenceRuntime.KuroMechanismTimelineSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMechanismTimelineSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMechanismTimelineSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UKuroMechanismTimelineSubsystem? GetSubSystem(UGameInstance? GameInstance)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroMechanismTimelineSubsystem>(__GetSubSystem_Internal(GameInstance?.NativePtr ?? IntPtr.Zero));
	}

	public void BindMechanismEvent(FTriggerMechanismEventDelegate? MechanismEventHandler)
	{
		__BindMechanismEvent_Internal(NativePtr, MechanismEventHandler?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSubSystem_Internal(nint GameInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindMechanismEvent_Internal(nint @this, nint MechanismEventHandler);

	static UKuroMechanismTimelineSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMechanismSequenceRuntime.KuroMechanismTimelineSubsystem");
	}

	protected UKuroMechanismTimelineSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
