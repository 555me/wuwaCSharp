using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIViewAudioEffectComponent")]
[UnrealStructLayout(216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 216)]
public class UUIViewAudioEffectComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIViewAudioEffectComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAudioCoverEnable;

	internal static int __PropertyOffset_AudioUiAlpha;

	internal static int __PropertyOffset_AudioUiCover;

	public unsafe bool bAudioCoverEnable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAudioCoverEnable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAudioCoverEnable) = value;
		}
	}

	public unsafe float AudioUiAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AudioUiAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AudioUiAlpha) = value;
		}
	}

	public unsafe float AudioUiCover
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AudioUiCover);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AudioUiCover) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIViewAudioEffectComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIViewAudioEffectComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUIViewAudioEffectComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIViewAudioEffectComponent");
	}

	protected UUIViewAudioEffectComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
