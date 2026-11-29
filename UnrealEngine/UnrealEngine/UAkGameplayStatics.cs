using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkGameplayStatics")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UAkGameplayStatics : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkGameplayStatics";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkGameplayStatics()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkGameplayStatics(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void WakeupFromSuspend();

	public static void UseReverbVolumes(bool inUseReverbVolumes, AActor? Actor)
	{
		__UseReverbVolumes_Internal(inUseReverbVolumes, Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnloadInitBank();

	public unsafe static void UnloadBankByName(string BankName)
	{
		FString BankName2 = FString.AllocTemp(BankName);
		__UnloadBankByName_Internal(in BankName2);
		FString.NativeDestruct(&BankName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Suspend(bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopProfilerCapture();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopOutputCapture();

	public static void StopAllAmbientSounds(UObject? WorldContextObject)
	{
		__StopAllAmbientSounds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopAll();

	public static void StopActor(AActor? Actor)
	{
		__StopActor_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void StartProfilerCapture(string Filename)
	{
		FString Filename2 = FString.AllocTemp(Filename);
		__StartProfilerCapture_Internal(in Filename2);
		FString.NativeDestruct(&Filename2);
	}

	public unsafe static void StartOutputCapture(string Filename)
	{
		FString Filename2 = FString.AllocTemp(Filename);
		__StartOutputCapture_Internal(in Filename2);
		FString.NativeDestruct(&Filename2);
	}

	public static void StartAllAmbientSounds(UObject? WorldContextObject)
	{
		__StartAllAmbientSounds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static UAkComponent? SpawnAkComponentAtLocation(UObject? WorldContextObject, UAkAudioEvent? AkEvent, FVector Location, FRotator Orientation, bool AutoPost, string EventName, bool AutoDestroy = true)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		UAkComponent? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(__SpawnAkComponentAtLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, AkEvent?.NativePtr ?? IntPtr.Zero, Location, Orientation, AutoPost, in EventName2, AutoDestroy));
		FString.NativeDestruct(&EventName2);
		return orCreateUObjectByNativePointer;
	}

	public static void SetSwitch(UAkSwitchValue? SwitchValue, AActor? Actor, FName SwitchGroup, FName SwitchState)
	{
		__SetSwitch_Internal(SwitchValue?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, SwitchGroup, SwitchState);
	}

	public unsafe static void SetSpeakerAngles(in TArray<float>? SpeakerAngles, float HeightAngle, string DeviceShareSet = "")
	{
		FString DeviceShareSet2 = FString.AllocTemp(DeviceShareSet);
		__SetSpeakerAngles_Internal((SpeakerAngles ?? new TArray<float>()).NativePtr, HeightAngle, in DeviceShareSet2);
		FString.NativeDestruct(&DeviceShareSet2);
	}

	public static void SetRTPCValue(UAkRtpc? RTPCValue, float Value, int InterpolationTimeMs, AActor? Actor, FName RTPC)
	{
		__SetRTPCValue_Internal(RTPCValue?.NativePtr ?? IntPtr.Zero, Value, InterpolationTimeMs, Actor?.NativePtr ?? IntPtr.Zero, RTPC);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetReflectionsOrder(int Order, bool RefreshPaths);

	public static void SetOutputBusVolume(float BusVolume, AActor? Actor)
	{
		__SetOutputBusVolume_Internal(BusVolume, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetMultiplePositions(UAkComponent? GameObjectAkComponent, TArray<FTransform>? Positions, EAkMultiPositionType MultiPositionType = EAkMultiPositionType.MultiDirections)
	{
		__SetMultiplePositions_Internal(GameObjectAkComponent?.NativePtr ?? IntPtr.Zero, (Positions ?? new TArray<FTransform>()).NativePtr, MultiPositionType);
	}

	public static void SetDistanceProbe(AActor? Listener, AActor? DistanceProbe)
	{
		__SetDistanceProbe_Internal(Listener?.NativePtr ?? IntPtr.Zero, DistanceProbe?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void SetCurrentAudioCultureAsync(string AudioCulture, in FOnSetCurrentAudioCultureCallback? Completed)
	{
		FString AudioCulture2 = FString.AllocTemp(AudioCulture);
		__SetCurrentAudioCultureAsync_Internal(in AudioCulture2, Completed?.NativePtr ?? 0);
		FString.NativeDestruct(&AudioCulture2);
	}

	public static void ResetRTPCValue(UAkRtpc? RTPCValue, int InterpolationTimeMs, AActor? Actor, FName RTPC)
	{
		__ResetRTPCValue_Internal(RTPCValue?.NativePtr ?? IntPtr.Zero, InterpolationTimeMs, Actor?.NativePtr ?? IntPtr.Zero, RTPC);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RenderAudio();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ReloadAudioAssetData();

	public unsafe static void PostEventByName(string EventName, AActor? Actor, bool bStopWhenAttachedToDestroyed = false)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		__PostEventByName_Internal(in EventName2, Actor?.NativePtr ?? IntPtr.Zero, bStopWhenAttachedToDestroyed);
		FString.NativeDestruct(&EventName2);
	}

	public static int PostEventByDummyGameObj(UAkAudioEvent? in_pAkEvent, in FOnAkPostEventCallback? PostEventCallback)
	{
		return __PostEventByDummyGameObj_Internal(in_pAkEvent?.NativePtr ?? IntPtr.Zero, PostEventCallback?.NativePtr ?? 0);
	}

	public unsafe static void PostEventAtLocationByName(string EventName, FVector Location, FRotator Orientation, UObject? WorldContextObject)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		__PostEventAtLocationByName_Internal(in EventName2, Location, Orientation, WorldContextObject?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&EventName2);
	}

	public unsafe static int PostEventAtLocation(UAkAudioEvent? AkEvent, FVector Location, FRotator Orientation, string EventName, UObject? WorldContextObject)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		int result = __PostEventAtLocation_Internal(AkEvent?.NativePtr ?? IntPtr.Zero, Location, Orientation, in EventName2, WorldContextObject?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&EventName2);
		return result;
	}

	public unsafe static int PostEvent(UAkAudioEvent? AkEvent, AActor? Actor, int CallbackMask, in FOnAkPostEventCallback? PostEventCallback, bool bStopWhenAttachedToDestroyed = false, string EventName = "")
	{
		FString EventName2 = FString.AllocTemp(EventName);
		int result = __PostEvent_Internal(AkEvent?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, CallbackMask, PostEventCallback?.NativePtr ?? 0, bStopWhenAttachedToDestroyed, in EventName2);
		FString.NativeDestruct(&EventName2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LoadInitBank();

	public unsafe static void LoadBankByName(string BankName)
	{
		FString BankName2 = FString.AllocTemp(BankName);
		__LoadBankByName_Internal(in BankName2);
		FString.NativeDestruct(&BankName2);
	}

	public static bool IsGame(UObject? WorldContextObject)
	{
		return __IsGame_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEditor();

	public static bool IsAudioEventActive(UAkAudioEvent? AudioEvent)
	{
		return __IsAudioEventActive_Internal(AudioEvent?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void GetSpeakerAngles(ref TArray<float>? SpeakerAngles, ref float HeightAngle, string DeviceShareSet = "")
	{
		FString DeviceShareSet2 = FString.AllocTemp(DeviceShareSet);
		fixed (float* ptr = &HeightAngle)
		{
			void* ptr2 = ptr;
			__GetSpeakerAngles_Internal((SpeakerAngles ?? new TArray<float>()).NativePtr, ref HeightAngle, in DeviceShareSet2);
			FString.NativeDestruct(&DeviceShareSet2);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetSourcePlayPosition(int PlayingID);

	public unsafe static void GetRTPCValue(UAkRtpc? RTPCValue, int PlayingID, ERTPCValueType InputValueType, ref float Value, ref ERTPCValueType OutputValueType, AActor? Actor, FName RTPC)
	{
		fixed (float* ptr = &Value)
		{
			void* ptr2 = ptr;
			fixed (ERTPCValueType* ptr3 = &OutputValueType)
			{
				void* ptr4 = ptr3;
				__GetRTPCValue_Internal(RTPCValue?.NativePtr ?? IntPtr.Zero, PlayingID, InputValueType, ref Value, ref OutputValueType, Actor?.NativePtr ?? IntPtr.Zero, RTPC);
			}
		}
	}

	public unsafe static string GetCurrentAudioCulture()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentAudioCulture_Internal());
	}

	public static TArray<string> GetAvailableAudioCultures()
	{
		return new TArray<string>(__GetAvailableAudioCultures_Internal(), null);
	}

	public unsafe static UAkComponent? GetAkComponent(USceneComponent? AttachToComponent, ref bool ComponentCreated, FName AttachPointName = default(FName), FVector Location = default(FVector), EAttachLocation LocationType = EAttachLocation.KeepRelativeOffset)
	{
		fixed (bool* ptr = &ComponentCreated)
		{
			void* ptr2 = ptr;
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(__GetAkComponent_Internal(AttachToComponent?.NativePtr ?? IntPtr.Zero, ref ComponentCreated, AttachPointName, Location, LocationType));
		}
	}

	public static UObject? GetAkAudioTypeUserData(UAkAudioType? Instance, UClassStackOnlyPtr Type)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetAkAudioTypeUserData_Internal(Instance?.NativePtr ?? IntPtr.Zero, Type._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ExecuteActionOnPlayingID(EAkActionOnEventType ActionType, int PlayingID, int TransitionDuration = 0, EAkCurveInterpolation FadeCurve = EAkCurveInterpolation.Linear);

	public static void ExecuteActionOnEvent(UAkAudioEvent? AkEvent, EAkActionOnEventType ActionType, AActor? Actor, int TransitionDuration = 0, EAkCurveInterpolation FadeCurve = EAkCurveInterpolation.Linear, int PlayingID = 0)
	{
		__ExecuteActionOnEvent_Internal(AkEvent?.NativePtr ?? IntPtr.Zero, ActionType, Actor?.NativePtr ?? IntPtr.Zero, TransitionDuration, FadeCurve, PlayingID);
	}

	public static void D_SetMultiplePositions(UAkComponent? GameObjectAkComponent, TArray<FTransformDouble>? Positions, EAkMultiPositionType MultiPositionType = EAkMultiPositionType.MultiDirections)
	{
		__D_SetMultiplePositions_Internal(GameObjectAkComponent?.NativePtr ?? IntPtr.Zero, (Positions ?? new TArray<FTransformDouble>()).NativePtr, MultiPositionType);
	}

	public unsafe static int D_PostEventAtLocation(UAkAudioEvent? AkEvent, FVectorDouble Location, FRotator Orientation, string EventName, UObject? WorldContextObject)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		int result = __D_PostEventAtLocation_Internal(AkEvent?.NativePtr ?? IntPtr.Zero, Location, Orientation, in EventName2, WorldContextObject?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&EventName2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearSoundBanksAndMedia();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearBanks();

	public static void CancelEventCallback(in FOnAkPostEventCallback? PostEventCallback)
	{
		__CancelEventCallback_Internal(PostEventCallback?.NativePtr ?? 0);
	}

	public unsafe static void AddOutputCaptureMarker(string MarkerText)
	{
		FString MarkerText2 = FString.AllocTemp(MarkerText);
		__AddOutputCaptureMarker_Internal(in MarkerText2);
		FString.NativeDestruct(&MarkerText2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UseReverbVolumes_Internal(bool inUseReverbVolumes, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnloadBankByName_Internal(in FString BankName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllAmbientSounds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartProfilerCapture_Internal(in FString Filename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartOutputCapture_Internal(in FString Filename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartAllAmbientSounds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnAkComponentAtLocation_Internal(nint WorldContextObject, nint AkEvent, FVector Location, FRotator Orientation, bool AutoPost, in FString EventName, bool AutoDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSwitch_Internal(nint SwitchValue, nint Actor, FName SwitchGroup, FName SwitchState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpeakerAngles_Internal(nint SpeakerAngles, float HeightAngle, in FString DeviceShareSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRTPCValue_Internal(nint RTPCValue, float Value, int InterpolationTimeMs, nint Actor, FName RTPC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOutputBusVolume_Internal(float BusVolume, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMultiplePositions_Internal(nint GameObjectAkComponent, nint Positions, EAkMultiPositionType MultiPositionType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDistanceProbe_Internal(nint Listener, nint DistanceProbe);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurrentAudioCultureAsync_Internal(in FString AudioCulture, nint Completed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetRTPCValue_Internal(nint RTPCValue, int InterpolationTimeMs, nint Actor, FName RTPC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostEventByName_Internal(in FString EventName, nint Actor, bool bStopWhenAttachedToDestroyed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostEventByDummyGameObj_Internal(nint in_pAkEvent, nint PostEventCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostEventAtLocationByName_Internal(in FString EventName, FVector Location, FRotator Orientation, nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostEventAtLocation_Internal(nint AkEvent, FVector Location, FRotator Orientation, in FString EventName, nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostEvent_Internal(nint AkEvent, nint Actor, int CallbackMask, nint PostEventCallback, bool bStopWhenAttachedToDestroyed, in FString EventName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadBankByName_Internal(in FString BankName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGame_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAudioEventActive_Internal(nint AudioEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSpeakerAngles_Internal(nint SpeakerAngles, ref float HeightAngle, in FString DeviceShareSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetRTPCValue_Internal(nint RTPCValue, int PlayingID, ERTPCValueType InputValueType, ref float Value, ref ERTPCValueType OutputValueType, nint Actor, FName RTPC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentAudioCulture_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAvailableAudioCultures_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAkComponent_Internal(nint AttachToComponent, ref bool ComponentCreated, FName AttachPointName, FVector Location, TEnumAsByte<EAttachLocation> LocationType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAkAudioTypeUserData_Internal(nint Instance, nint Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteActionOnEvent_Internal(nint AkEvent, EAkActionOnEventType ActionType, nint Actor, int TransitionDuration, EAkCurveInterpolation FadeCurve, int PlayingID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetMultiplePositions_Internal(nint GameObjectAkComponent, nint Positions, EAkMultiPositionType MultiPositionType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __D_PostEventAtLocation_Internal(nint AkEvent, FVectorDouble Location, FRotator Orientation, in FString EventName, nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelEventCallback_Internal(nint PostEventCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddOutputCaptureMarker_Internal(in FString MarkerText);

	static UAkGameplayStatics()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkGameplayStatics");
	}

	protected UAkGameplayStatics(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
