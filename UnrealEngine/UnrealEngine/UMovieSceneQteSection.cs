#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneQteSection")]
[UnrealStructLayout(544, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 544)]
public class UMovieSceneQteSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneQteSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Params;

	private FMovieSceneQteParams? _Params;

	public FMovieSceneQteParams Params
	{
		get
		{
			FastCheckIsValid();
			return _Params ?? (_Params = new FMovieSceneQteParams(NativePtr + __PropertyOffset_Params, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneQteParams.StaticStruct(), NativePtr + __PropertyOffset_Params, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneQteSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneQteSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneQteSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneQteSection");
	}

	protected UMovieSceneQteSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
