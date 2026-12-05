#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroTriggerVolumeManager")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public class UKuroTriggerVolumeManager : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroTriggerVolumeManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnTriggerVolumeAddToSubsystem;

	private FTriggerVolumeMapUpdateDelegate? _OnTriggerVolumeAddToSubsystem;

	internal static int __PropertyOffset_OnTriggerVolumeRemoveFromSubsystem;

	private FTriggerVolumeMapUpdateDelegate? _OnTriggerVolumeRemoveFromSubsystem;

	internal static int __PropertyOffset_KuroTriggerVolumeMap;

	private TMap<FName, AActor>? _KuroTriggerVolumeMap;

	public FTriggerVolumeMapUpdateDelegate OnTriggerVolumeAddToSubsystem
	{
		get
		{
			FastCheckIsValid();
			return _OnTriggerVolumeAddToSubsystem ?? (_OnTriggerVolumeAddToSubsystem = new FTriggerVolumeMapUpdateDelegate(NativePtr + __PropertyOffset_OnTriggerVolumeAddToSubsystem, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTriggerVolumeAddToSubsystem, value?.NativePtr ?? 0);
		}
	}

	public FTriggerVolumeMapUpdateDelegate OnTriggerVolumeRemoveFromSubsystem
	{
		get
		{
			FastCheckIsValid();
			return _OnTriggerVolumeRemoveFromSubsystem ?? (_OnTriggerVolumeRemoveFromSubsystem = new FTriggerVolumeMapUpdateDelegate(NativePtr + __PropertyOffset_OnTriggerVolumeRemoveFromSubsystem, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTriggerVolumeRemoveFromSubsystem, value?.NativePtr ?? 0);
		}
	}

	public TMap<FName, AActor> KuroTriggerVolumeMap
	{
		get
		{
			FastCheckIsValid();
			return _KuroTriggerVolumeMap ?? (_KuroTriggerVolumeMap = new TMap<FName, AActor>(NativePtr + __PropertyOffset_KuroTriggerVolumeMap, this));
		}
		set
		{
			KuroTriggerVolumeMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTriggerVolumeManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTriggerVolumeManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public AActor? GetKuroTriggerVolume(FName ActorKey)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetKuroTriggerVolume_Internal(NativePtr, ActorKey));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroTriggerVolume_Internal(nint @this, FName ActorKey);

	static UKuroTriggerVolumeManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroTriggerVolumeManager");
	}

	protected UKuroTriggerVolumeManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
