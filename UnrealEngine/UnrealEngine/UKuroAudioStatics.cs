using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAudioStatics")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAudioStatics : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudio.KuroAudioStatics";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioStatics()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioStatics(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void StopAll(AActor? Actor)
	{
		__StopAll_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void SetSwitch(string SwitchGroup, string SwitchState, AActor? Actor)
	{
		FString SwitchGroup2 = FString.AllocTemp(SwitchGroup);
		FString SwitchState2 = FString.AllocTemp(SwitchState);
		__SetSwitch_Internal(in SwitchGroup2, in SwitchState2, Actor?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&SwitchGroup2);
		FString.NativeDestruct(&SwitchState2);
	}

	public unsafe static void SetState(string StateGroup, string State)
	{
		FString StateGroup2 = FString.AllocTemp(StateGroup);
		FString State2 = FString.AllocTemp(State);
		__SetState_Internal(in StateGroup2, in State2);
		FString.NativeDestruct(&StateGroup2);
		FString.NativeDestruct(&State2);
	}

	public unsafe static void SetRtpcValue(string RtpcName, float Value, AActor? Actor = null, int TransitionDuration = 0, EAudioFadeCurve TransitionFadeCurve = EAudioFadeCurve.Linear)
	{
		FString RtpcName2 = FString.AllocTemp(RtpcName);
		__SetRtpcValue_Internal(in RtpcName2, Value, Actor?.NativePtr ?? IntPtr.Zero, TransitionDuration, TransitionFadeCurve);
		FString.NativeDestruct(&RtpcName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetIosAuditPackage(bool IsAuditPackage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseSpeakerRouteEnabled(bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseAudioHapticVolumeComp(float Comp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseAudioHapticSettingActive(bool bSettingActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseAudioHapticSceneScale(float Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseAudioHapticScale(float Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseAudioHapticEnabled(bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDualSenseAudioHapticContextActive(bool bContextActive);

	public unsafe static void SeekOnEventName(string EventName, int Position, AActor? Actor = null, int PlayingId = 0, bool bSnapToMarker = false)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		__SeekOnEventName_Internal(in EventName2, Position, Actor?.NativePtr ?? IntPtr.Zero, PlayingId, bSnapToMarker);
		FString.NativeDestruct(&EventName2);
	}

	public static void PostNotifyEvent(UAkAudioEvent? NotifyEvent, AActor? Actor)
	{
		__PostNotifyEvent_Internal(NotifyEvent?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void PostEventWithMidiNote(UAkAudioEvent? AudioEvent, byte Note, AActor? Actor = null)
	{
		__PostEventWithMidiNote_Internal(AudioEvent?.NativePtr ?? IntPtr.Zero, Note, Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDualSenseSpeakerRouteActive();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDualSenseAudioHapticRouting();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDualSenseAudioHapticEnabled();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDolbyAtmosGameSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsAndroidApiUsingOpenSL();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetSourcePlayPosition(int PlayingId, bool bExtrapolate = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetDualSenseAudioHapticScale();

	public static UKuroAudioEnvironmentSubsystem? GetAudioEnvironmentSubsystem(UWorld? World)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroAudioEnvironmentSubsystem>(__GetAudioEnvironmentSubsystem_Internal(World?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static UAkComponent? GetAkComponent(USceneComponent? Parent, in FName SocketName, ref bool bCreated)
	{
		fixed (FName* ptr = &SocketName)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &bCreated)
			{
				void* ptr4 = ptr3;
				return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(__GetAkComponent_Internal(Parent?.NativePtr ?? IntPtr.Zero, in SocketName, ref bCreated));
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ExecuteActionOnPlayingId(int PlayingId, EAudioActionType ActionType, int TransitionDuration = 500, EAudioFadeCurve TransitionFadeCurve = EAudioFadeCurve.Linear);

	public unsafe static void ExecuteActionOnEventName(string EventName, EAudioActionType ActionType, AActor? Actor = null, int TransitionDuration = 500, EAudioFadeCurve TransitionFadeCurve = EAudioFadeCurve.Linear)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		__ExecuteActionOnEventName_Internal(in EventName2, ActionType, Actor?.NativePtr ?? IntPtr.Zero, TransitionDuration, TransitionFadeCurve);
		FString.NativeDestruct(&EventName2);
	}

	public static void ExecuteActionOnEvent(UAkAudioEvent? AudioEvent, EAudioActionType ActionType, AActor? Actor = null, int TransitionDuration = 500, EAudioFadeCurve TransitionFadeCurve = EAudioFadeCurve.Linear)
	{
		__ExecuteActionOnEvent_Internal(AudioEvent?.NativePtr ?? IntPtr.Zero, ActionType, Actor?.NativePtr ?? IntPtr.Zero, TransitionDuration, TransitionFadeCurve);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ChangeIosAudioSessionProperties();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAll_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSwitch_Internal(in FString SwitchGroup, in FString SwitchState, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetState_Internal(in FString StateGroup, in FString State);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRtpcValue_Internal(in FString RtpcName, float Value, nint Actor, int TransitionDuration, EAudioFadeCurve TransitionFadeCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SeekOnEventName_Internal(in FString EventName, int Position, nint Actor, int PlayingId, bool bSnapToMarker);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostNotifyEvent_Internal(nint NotifyEvent, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostEventWithMidiNote_Internal(nint AudioEvent, byte Note, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAudioEnvironmentSubsystem_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAkComponent_Internal(nint Parent, in FName SocketName, ref bool bCreated);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteActionOnEventName_Internal(in FString EventName, EAudioActionType ActionType, nint Actor, int TransitionDuration, EAudioFadeCurve TransitionFadeCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteActionOnEvent_Internal(nint AudioEvent, EAudioActionType ActionType, nint Actor, int TransitionDuration, EAudioFadeCurve TransitionFadeCurve);

	static UKuroAudioStatics()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudio.KuroAudioStatics");
	}

	protected UKuroAudioStatics(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
