#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroLevelPlaySubsystem")]
[UnrealStructLayout(480, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public class UKuroLevelPlaySubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroLevelPlaySubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnSpecificTagActorHit;

	private FSpecificTagActorHitSignature? _OnSpecificTagActorHit;

	internal static int __PropertyOffset_OnSpecificTagActorBeginOverlap;

	private FSpecificTagActorBeginOverlapSignature? _OnSpecificTagActorBeginOverlap;

	internal static int __PropertyOffset_OnSpecificTagObjectStartRelayCollisionEvent;

	private FSpecificTagRelaySignature? _OnSpecificTagObjectStartRelayCollisionEvent;

	internal static int __PropertyOffset_OnSpecificTagObjectEndRelayCollisionEvent;

	private FSpecificTagRelaySignature? _OnSpecificTagObjectEndRelayCollisionEvent;

	internal static int __PropertyOffset_OnLoopTeleportVolumeRegistered;

	private FLoopTeleportVolumeRegisteredSignature? _OnLoopTeleportVolumeRegistered;

	internal static int __PropertyOffset_ManagedObjects;

	private TSet<TWeakObjectPtr<UObject>>? _ManagedObjects;

	internal static int __PropertyOffset_LoopTeleportVolumes;

	private TArray<TWeakObjectPtr<AKuroLoopTeleportVolume>>? _LoopTeleportVolumes;

	public FSpecificTagActorHitSignature OnSpecificTagActorHit
	{
		get
		{
			FastCheckIsValid();
			return _OnSpecificTagActorHit ?? (_OnSpecificTagActorHit = new FSpecificTagActorHitSignature(NativePtr + __PropertyOffset_OnSpecificTagActorHit, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSpecificTagActorHit, value?.NativePtr ?? 0);
		}
	}

	public FSpecificTagActorBeginOverlapSignature OnSpecificTagActorBeginOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnSpecificTagActorBeginOverlap ?? (_OnSpecificTagActorBeginOverlap = new FSpecificTagActorBeginOverlapSignature(NativePtr + __PropertyOffset_OnSpecificTagActorBeginOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSpecificTagActorBeginOverlap, value?.NativePtr ?? 0);
		}
	}

	public FSpecificTagRelaySignature OnSpecificTagObjectStartRelayCollisionEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnSpecificTagObjectStartRelayCollisionEvent ?? (_OnSpecificTagObjectStartRelayCollisionEvent = new FSpecificTagRelaySignature(NativePtr + __PropertyOffset_OnSpecificTagObjectStartRelayCollisionEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSpecificTagObjectStartRelayCollisionEvent, value?.NativePtr ?? 0);
		}
	}

	public FSpecificTagRelaySignature OnSpecificTagObjectEndRelayCollisionEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnSpecificTagObjectEndRelayCollisionEvent ?? (_OnSpecificTagObjectEndRelayCollisionEvent = new FSpecificTagRelaySignature(NativePtr + __PropertyOffset_OnSpecificTagObjectEndRelayCollisionEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSpecificTagObjectEndRelayCollisionEvent, value?.NativePtr ?? 0);
		}
	}

	public FLoopTeleportVolumeRegisteredSignature OnLoopTeleportVolumeRegistered
	{
		get
		{
			FastCheckIsValid();
			return _OnLoopTeleportVolumeRegistered ?? (_OnLoopTeleportVolumeRegistered = new FLoopTeleportVolumeRegisteredSignature(NativePtr + __PropertyOffset_OnLoopTeleportVolumeRegistered, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLoopTeleportVolumeRegistered, value?.NativePtr ?? 0);
		}
	}

	public TSet<TWeakObjectPtr<UObject>> ManagedObjects
	{
		get
		{
			FastCheckIsValid();
			return _ManagedObjects ?? (_ManagedObjects = new TSet<TWeakObjectPtr<UObject>>(NativePtr + __PropertyOffset_ManagedObjects, this));
		}
		set
		{
			ManagedObjects.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<AKuroLoopTeleportVolume>> LoopTeleportVolumes
	{
		get
		{
			FastCheckIsValid();
			return _LoopTeleportVolumes ?? (_LoopTeleportVolumes = new TArray<TWeakObjectPtr<AKuroLoopTeleportVolume>>(NativePtr + __PropertyOffset_LoopTeleportVolumes, this));
		}
		set
		{
			LoopTeleportVolumes.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLevelPlaySubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLevelPlaySubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterObject(UObject? InKuroLevelPlayObject)
	{
		__UnregisterObject_Internal(NativePtr, InKuroLevelPlayObject?.NativePtr ?? IntPtr.Zero);
	}

	public void UnregisterLoopTeleportVolume(AKuroLoopTeleportVolume? Volume)
	{
		__UnregisterLoopTeleportVolume_Internal(NativePtr, Volume?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterObject(UObject? InKuroLevelPlayObject)
	{
		__RegisterObject_Internal(NativePtr, InKuroLevelPlayObject?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterLoopTeleportVolume(AKuroLoopTeleportVolume? Volume)
	{
		__RegisterLoopTeleportVolume_Internal(NativePtr, Volume?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterEntityToLevelPlay(int LevelPlayId, int EntityId)
	{
		__RegisterEntityToLevelPlay_Internal(NativePtr, LevelPlayId, EntityId);
	}

	public void ProcessAllItems()
	{
		__ProcessAllItems_Internal(NativePtr);
	}

	public TArray<AKuroLoopTeleportVolume> GetRegisteredLoopTeleportVolumes()
	{
		return new TArray<AKuroLoopTeleportVolume>(__GetRegisteredLoopTeleportVolumes_Internal(NativePtr), null);
	}

	public unsafe static bool D_FindTeleportSpot(AActor? TestActor, UPrimitiveComponent? TestPrimitiveComponent, FVectorDouble InPlaceLocation, FRotator TestRotation, byte Iterations, ref FVectorDouble OutPlaceLocation)
	{
		fixed (FVectorDouble* ptr = &OutPlaceLocation)
		{
			void* ptr2 = ptr;
			return __D_FindTeleportSpot_Internal(TestActor?.NativePtr ?? IntPtr.Zero, TestPrimitiveComponent?.NativePtr ?? IntPtr.Zero, InPlaceLocation, TestRotation, Iterations, ref OutPlaceLocation);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterObject_Internal(nint @this, nint InKuroLevelPlayObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterLoopTeleportVolume_Internal(nint @this, nint Volume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterObject_Internal(nint @this, nint InKuroLevelPlayObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterLoopTeleportVolume_Internal(nint @this, nint Volume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterEntityToLevelPlay_Internal(nint @this, int LevelPlayId, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ProcessAllItems_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRegisteredLoopTeleportVolumes_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_FindTeleportSpot_Internal(nint TestActor, nint TestPrimitiveComponent, FVectorDouble InPlaceLocation, FRotator TestRotation, byte Iterations, ref FVectorDouble OutPlaceLocation);

	static UKuroLevelPlaySubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroLevelPlaySubsystem");
	}

	protected UKuroLevelPlaySubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
