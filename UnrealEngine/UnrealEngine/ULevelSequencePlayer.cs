#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LevelSequence.LevelSequencePlayer")]
[UnrealStructLayout(2160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2160)]
public class ULevelSequencePlayer : UMovieSceneSequencePlayer, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LevelSequence.LevelSequencePlayer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnCameraCut;

	private FOnLevelSequencePlayerCameraCutEvent? _OnCameraCut;

	internal static int __PropertyOffset_OnSequenceObjectSpawned;

	private FOnSequenceObjectSpawned? _OnSequenceObjectSpawned;

	public FOnLevelSequencePlayerCameraCutEvent OnCameraCut
	{
		get
		{
			FastCheckIsValid();
			return _OnCameraCut ?? (_OnCameraCut = new FOnLevelSequencePlayerCameraCutEvent(NativePtr + __PropertyOffset_OnCameraCut, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCameraCut, value?.NativePtr ?? 0);
		}
	}

	public FOnSequenceObjectSpawned OnSequenceObjectSpawned
	{
		get
		{
			FastCheckIsValid();
			return _OnSequenceObjectSpawned ?? (_OnSequenceObjectSpawned = new FOnSequenceObjectSpawned(NativePtr + __PropertyOffset_OnSequenceObjectSpawned, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSequenceObjectSpawned, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULevelSequencePlayer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULevelSequencePlayer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool RequestFirstFramePrewarm()
	{
		return __RequestFirstFramePrewarm_Internal(NativePtr);
	}

	public AActor? GetSpawnedActorByGuid(FGuid Guid, bool bIncludeSubSequence = false)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetSpawnedActorByGuid_Internal(NativePtr, Guid, bIncludeSubSequence));
	}

	public int GetResidentCount()
	{
		return __GetResidentCount_Internal(NativePtr);
	}

	public TArray<UObject> GetAllSpawnedObjects()
	{
		return new TArray<UObject>(__GetAllSpawnedObjects_Internal(NativePtr), null);
	}

	public UCameraComponent? GetActiveCameraComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCameraComponent>(__GetActiveCameraComponent_Internal(NativePtr));
	}

	public static ULevelSequencePlayer? CreateLevelSequencePlayer(UObject? WorldContextObject, ULevelSequence? LevelSequence, FMovieSceneSequencePlaybackSettings? Settings, ref ALevelSequenceActor? OutActor)
	{
		nint OutActor2 = OutActor?.NativePtr ?? IntPtr.Zero;
		ULevelSequencePlayer? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequencePlayer>(__CreateLevelSequencePlayer_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LevelSequence?.NativePtr ?? IntPtr.Zero, (Settings ?? new FMovieSceneSequencePlaybackSettings()).NativePtr, ref OutActor2));
		OutActor = BuiltinUtils.GetOrCreateUObjectByNativePointer<ALevelSequenceActor>(OutActor2);
		return orCreateUObjectByNativePointer;
	}

	public void CleanUnboundSpawnable()
	{
		__CleanUnboundSpawnable_Internal(NativePtr);
	}

	public void CancelPreparation()
	{
		__CancelPreparation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RequestFirstFramePrewarm_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSpawnedActorByGuid_Internal(nint @this, FGuid Guid, bool bIncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetResidentCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllSpawnedObjects_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveCameraComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateLevelSequencePlayer_Internal(nint WorldContextObject, nint LevelSequence, nint Settings, ref nint OutActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CleanUnboundSpawnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelPreparation_Internal(nint @this);

	static ULevelSequencePlayer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LevelSequence.LevelSequencePlayer");
	}

	protected ULevelSequencePlayer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
