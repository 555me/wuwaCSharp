using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSceneInteractionActorSystem")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroSceneInteractionActorSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSceneInteractionActorSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSceneInteractionActorSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSceneInteractionActorSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool SwitchToState(int HandleId, EKuroSceneInteractionState TargetState, bool NeedTransition)
	{
		return __SwitchToState_Internal(NativePtr, HandleId, TargetState, NeedTransition);
	}

	public void SetSequenceWithTargetLevelActor(ALevelSequenceActor? LevelSequenceActor, ULevelSequence? InSequence, AActor? TargetLevelActor)
	{
		__SetSequenceWithTargetLevelActor_Internal(NativePtr, LevelSequenceActor?.NativePtr ?? IntPtr.Zero, InSequence?.NativePtr ?? IntPtr.Zero, TargetLevelActor?.NativePtr ?? IntPtr.Zero);
	}

	public EKuroSceneInteractionState GetCurrentState(int HandleId)
	{
		return __GetCurrentState_Internal(NativePtr, HandleId);
	}

	public bool DestroySceneInteractionLevel(int HandleId)
	{
		return __DestroySceneInteractionLevel_Internal(NativePtr, HandleId);
	}

	public unsafe int CreateSceneInteractionLevel(string InLevelName, EKuroSceneInteractionState InitState, FVector Location, FRotator Rotation)
	{
		FString InLevelName2 = FString.AllocTemp(InLevelName);
		int result = __CreateSceneInteractionLevel_Internal(NativePtr, in InLevelName2, InitState, Location, Rotation);
		FString.NativeDestruct(&InLevelName2);
		return result;
	}

	public unsafe void BindActorToLevelSequenceActor(AActor? ActorToBind, ALevelSequenceActor? LevelSequenceActor, string BindingName)
	{
		FString BindingName2 = FString.AllocTemp(BindingName);
		__BindActorToLevelSequenceActor_Internal(NativePtr, ActorToBind?.NativePtr ?? IntPtr.Zero, LevelSequenceActor?.NativePtr ?? IntPtr.Zero, in BindingName2);
		FString.NativeDestruct(&BindingName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SwitchToState_Internal(nint @this, int HandleId, EKuroSceneInteractionState TargetState, bool NeedTransition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSequenceWithTargetLevelActor_Internal(nint @this, nint LevelSequenceActor, nint InSequence, nint TargetLevelActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroSceneInteractionState __GetCurrentState_Internal(nint @this, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DestroySceneInteractionLevel_Internal(nint @this, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CreateSceneInteractionLevel_Internal(nint @this, in FString InLevelName, EKuroSceneInteractionState InitState, FVector Location, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindActorToLevelSequenceActor_Internal(nint @this, nint ActorToBind, nint LevelSequenceActor, in FString BindingName);

	static UKuroSceneInteractionActorSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSceneInteractionActorSystem");
	}

	protected UKuroSceneInteractionActorSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
