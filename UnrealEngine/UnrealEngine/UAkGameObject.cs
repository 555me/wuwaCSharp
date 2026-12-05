using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkGameObject")]
[UnrealStructLayout(608, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 608)]
public class UAkGameObject : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkGameObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AkAudioEvent;

	internal static int __PropertyOffset_EventName;

	public unsafe UAkAudioEvent? AkAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_AkAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AkAudioEvent), value);
		}
	}

	public unsafe string EventName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_EventName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_EventName), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkGameObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkGameObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public unsafe void SetRTPCValue(UAkRtpc? RTPCValue, float Value, int InterpolationTimeMs, string RTPC)
	{
		FString RTPC2 = FString.AllocTemp(RTPC);
		__SetRTPCValue_Internal(NativePtr, RTPCValue?.NativePtr ?? IntPtr.Zero, Value, InterpolationTimeMs, in RTPC2);
		FString.NativeDestruct(&RTPC2);
	}

	public int PostAssociatedAkEvent(int CallbackMask, in FOnAkPostEventCallback? PostEventCallback)
	{
		return __PostAssociatedAkEvent_Internal(NativePtr, CallbackMask, PostEventCallback?.NativePtr ?? 0);
	}

	public unsafe int PostAkEvent(UAkAudioEvent? AkEvent, int CallbackMask, in FOnAkPostEventCallback? PostEventCallback, string InEventName)
	{
		FString InEventName2 = FString.AllocTemp(InEventName);
		int result = __PostAkEvent_Internal(NativePtr, AkEvent?.NativePtr ?? IntPtr.Zero, CallbackMask, PostEventCallback?.NativePtr ?? 0, in InEventName2);
		FString.NativeDestruct(&InEventName2);
		return result;
	}

	public unsafe void GetRTPCValue(UAkRtpc? RTPCValue, ERTPCValueType InputValueType, ref float Value, ref ERTPCValueType OutputValueType, string RTPC, int PlayingID = 0)
	{
		FString RTPC2 = FString.AllocTemp(RTPC);
		fixed (float* ptr = &Value)
		{
			void* ptr2 = ptr;
			fixed (ERTPCValueType* ptr3 = &OutputValueType)
			{
				void* ptr4 = ptr3;
				__GetRTPCValue_Internal(NativePtr, RTPCValue?.NativePtr ?? IntPtr.Zero, InputValueType, ref Value, ref OutputValueType, in RTPC2, PlayingID);
				FString.NativeDestruct(&RTPC2);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRTPCValue_Internal(nint @this, nint RTPCValue, float Value, int InterpolationTimeMs, in FString RTPC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostAssociatedAkEvent_Internal(nint @this, int CallbackMask, nint PostEventCallback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __PostAkEvent_Internal(nint @this, nint AkEvent, int CallbackMask, nint PostEventCallback, in FString InEventName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetRTPCValue_Internal(nint @this, nint RTPCValue, ERTPCValueType InputValueType, ref float Value, ref ERTPCValueType OutputValueType, in FString RTPC, int PlayingID);

	static UAkGameObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkGameObject");
	}

	protected UAkGameObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
