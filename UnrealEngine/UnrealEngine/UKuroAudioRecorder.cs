using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAudioRecorder")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public class UKuroAudioRecorder : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAudioRecorder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OutSequence;

	internal static int __PropertyOffset_AudioTrack;

	public unsafe ULevelSequence? OutSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequence>((void**)(NativePtr + __PropertyOffset_OutSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OutSequence), value);
		}
	}

	public unsafe UMovieSceneAkAudioEventTrack? AudioTrack
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneAkAudioEventTrack>((void**)(NativePtr + __PropertyOffset_AudioTrack));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AudioTrack), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioRecorder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioRecorder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroAudioRecorder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAudioRecorder");
	}

	protected UKuroAudioRecorder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
