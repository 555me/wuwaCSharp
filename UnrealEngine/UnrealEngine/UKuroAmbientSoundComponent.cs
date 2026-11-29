#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAmbientSoundComponent")]
[UnrealStructLayout(656, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public class UKuroAmbientSoundComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudio.KuroAmbientSoundComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AudioEvent;

	internal static int __PropertyOffset_bAutoPlay;

	internal static int __PropertyOffset_AttenuationScalingFactor;

	internal static int __PropertyOffset_SoundPositions;

	private TArray<FTransform>? _SoundPositions;

	public unsafe UAkAudioEvent? AudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_AudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AudioEvent), value);
		}
	}

	public unsafe bool bAutoPlay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoPlay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoPlay) = value;
		}
	}

	public unsafe float AttenuationScalingFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttenuationScalingFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttenuationScalingFactor) = value;
		}
	}

	public TArray<FTransform> SoundPositions
	{
		get
		{
			FastCheckIsValid();
			return _SoundPositions ?? (_SoundPositions = new TArray<FTransform>(NativePtr + __PropertyOffset_SoundPositions, this));
		}
		set
		{
			SoundPositions.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAmbientSoundComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAmbientSoundComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopSound()
	{
		__StopSound_Internal(NativePtr);
	}

	public void PlaySound()
	{
		__PlaySound_Internal(NativePtr);
	}

	public bool IsPlaying()
	{
		return __IsPlaying_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopSound_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlaySound_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlaying_Internal(nint @this);

	static UKuroAmbientSoundComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudio.KuroAmbientSoundComponent");
	}

	protected UKuroAmbientSoundComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
