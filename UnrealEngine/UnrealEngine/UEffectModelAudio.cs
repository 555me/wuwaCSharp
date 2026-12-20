#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelAudio")]
[UnrealStructLayout(192, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 192)]
public class UEffectModelAudio : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelAudio";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AudioEvent;

	internal static int __PropertyOffset_LocationOffsets;

	private TArray<FVector>? _LocationOffsets;

	internal static int __PropertyOffset_FadeOutTime;

	internal static int __PropertyOffset_FadeOutCurve;

	internal static int __PropertyOffset_KeepAlive;

	internal static int __PropertyOffset_EnableOcclusion;

	internal static int __PropertyOffset_TrailingAudioEvent;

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

	public TArray<FVector> LocationOffsets
	{
		get
		{
			FastCheckIsValid();
			return _LocationOffsets ?? (_LocationOffsets = new TArray<FVector>(NativePtr + __PropertyOffset_LocationOffsets, this));
		}
		set
		{
			LocationOffsets.CopyAssign(value);
		}
	}

	public unsafe int FadeOutTime
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FadeOutTime);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FadeOutTime) = value;
		}
	}

	public unsafe EAudioFadeCurve FadeOutCurve
	{
		get
		{
			return *(EAudioFadeCurve*)(NativePtr + __PropertyOffset_FadeOutCurve);
		}
		set
		{
			*(EAudioFadeCurve*)(NativePtr + __PropertyOffset_FadeOutCurve) = value;
		}
	}

	public unsafe bool KeepAlive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_KeepAlive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_KeepAlive) = value;
		}
	}

	public unsafe bool EnableOcclusion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableOcclusion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableOcclusion) = value;
		}
	}

	public unsafe UAkAudioEvent? TrailingAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_TrailingAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TrailingAudioEvent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelAudio()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelAudio(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelAudio()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelAudio");
	}

	protected UEffectModelAudio(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
