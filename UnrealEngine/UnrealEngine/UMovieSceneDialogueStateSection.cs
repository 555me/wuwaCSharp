using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneDialogueStateSection")]
[UnrealStructLayout(328, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 328)]
public class UMovieSceneDialogueStateSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneDialogueStateSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SectionData;

	public unsafe FDialogueStateStruct SectionData
	{
		get
		{
			return *(FDialogueStateStruct*)(NativePtr + __PropertyOffset_SectionData);
		}
		set
		{
			*(FDialogueStateStruct*)(NativePtr + __PropertyOffset_SectionData) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneDialogueStateSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneDialogueStateSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneDialogueStateSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneDialogueStateSection");
	}

	protected UMovieSceneDialogueStateSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
