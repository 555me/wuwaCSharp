using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkAudioEvent")]
[UnrealStructLayout(288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class UAkAudioEvent : UAkAudioType, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkAudioEvent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxAttenuationRadius;

	internal static int __PropertyOffset_IsInfinite;

	internal static int __PropertyOffset_MinimumDuration;

	internal static int __PropertyOffset_MaximumDuration;

	public unsafe float MaxAttenuationRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxAttenuationRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxAttenuationRadius) = value;
		}
	}

	public unsafe bool IsInfinite
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsInfinite);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsInfinite) = value;
		}
	}

	public unsafe float MinimumDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinimumDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinimumDuration) = value;
		}
	}

	public unsafe float MaximumDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaximumDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaximumDuration) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkAudioEvent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkAudioEvent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int PostOnGameObject(UAkGameObject? GameObject, in FOnAkPostEventCallback? Delegate, int CallbackMask)
	{
		return __PostOnGameObject_Internal(NativePtr, GameObject?.NativePtr ?? IntPtr.Zero, Delegate?.NativePtr ?? 0, CallbackMask);
	}

	public int PostOnComponent(UAkComponent? Component, in FOnAkPostEventCallback? Delegate, int CallbackMask, bool bStopWhenAttachedObjectDestroyed)
	{
		return __PostOnComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, Delegate?.NativePtr ?? 0, CallbackMask, bStopWhenAttachedObjectDestroyed);
	}

	public int PostOnActor(AActor? Actor, in FOnAkPostEventCallback? Delegate, int CallbackMask, bool bStopWhenAttachedObjectDestroyed)
	{
		return __PostOnActor_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero, Delegate?.NativePtr ?? 0, CallbackMask, bStopWhenAttachedObjectDestroyed);
	}

	public int PostAtLocation(FVector Location, FRotator Orientation, in FOnAkPostEventCallback? Callback, int CallbackMask, UObject? WorldContextObject)
	{
		return __PostAtLocation_Internal(NativePtr, Location, Orientation, Callback?.NativePtr ?? 0, CallbackMask, WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public int ExecuteAction(EAkActionOnEventType ActionType, AActor? Actor, int PlayingID = 0, int TransitionDuration = 0, EAkCurveInterpolation FadeCurve = EAkCurveInterpolation.Linear)
	{
		return __ExecuteAction_Internal(NativePtr, ActionType, Actor?.NativePtr ?? IntPtr.Zero, PlayingID, TransitionDuration, FadeCurve);
	}

	public int D_PostAtLocation(FVectorDouble Location, FRotator Orientation, in FOnAkPostEventCallback? Callback, int CallbackMask, UObject? WorldContextObject)
	{
		return __D_PostAtLocation_Internal(NativePtr, Location, Orientation, Callback?.NativePtr ?? 0, CallbackMask, WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostOnGameObject_Internal(nint @this, nint GameObject, nint Delegate, int CallbackMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostOnComponent_Internal(nint @this, nint Component, nint Delegate, int CallbackMask, bool bStopWhenAttachedObjectDestroyed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostOnActor_Internal(nint @this, nint Actor, nint Delegate, int CallbackMask, bool bStopWhenAttachedObjectDestroyed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostAtLocation_Internal(nint @this, FVector Location, FRotator Orientation, nint Callback, int CallbackMask, nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __ExecuteAction_Internal(nint @this, EAkActionOnEventType ActionType, nint Actor, int PlayingID, int TransitionDuration, EAkCurveInterpolation FadeCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __D_PostAtLocation_Internal(nint @this, FVectorDouble Location, FRotator Orientation, nint Callback, int CallbackMask, nint WorldContextObject);

	static UAkAudioEvent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkAudioEvent");
	}

	protected UAkAudioEvent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
