#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneDialogueStateTrack")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UMovieSceneDialogueStateTrack : UMovieSceneNameableTrack, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneDialogueStateTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sections;

	private TArray<UMovieSceneSection>? _Sections;

	public TArray<UMovieSceneSection> Sections
	{
		get
		{
			FastCheckIsValid();
			return _Sections ?? (_Sections = new TArray<UMovieSceneSection>(NativePtr + __PropertyOffset_Sections, this));
		}
		set
		{
			Sections.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneDialogueStateTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneDialogueStateTrack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneDialogueStateTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneDialogueStateTrack");
	}

	protected UMovieSceneDialogueStateTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
