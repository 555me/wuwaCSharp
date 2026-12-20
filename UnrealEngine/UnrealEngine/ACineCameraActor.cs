#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CineCameraActor")]
[UnrealStructLayout(3856, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3856)]
public class ACineCameraActor : ACameraActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CinematicCamera.CineCameraActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LookatTrackingSettings;

	private FCameraLookatTrackingSettings? _LookatTrackingSettings;

	public FCameraLookatTrackingSettings LookatTrackingSettings
	{
		get
		{
			FastCheckIsValid();
			return _LookatTrackingSettings ?? (_LookatTrackingSettings = new FCameraLookatTrackingSettings(NativePtr + __PropertyOffset_LookatTrackingSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraLookatTrackingSettings.StaticStruct(), NativePtr + __PropertyOffset_LookatTrackingSettings, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ACineCameraActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ACineCameraActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public UCineCameraComponent? GetCineCameraComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCineCameraComponent>(__GetCineCameraComponent_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCineCameraComponent_Internal(nint @this);

	static ACineCameraActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CinematicCamera.CineCameraActor");
	}

	protected ACineCameraActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
