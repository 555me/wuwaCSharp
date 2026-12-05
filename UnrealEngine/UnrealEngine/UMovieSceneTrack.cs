#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneTrack")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public abstract class UMovieSceneTrack : UMovieSceneSignedObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneTrack";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TrackTags;

	private TArray<FName>? _TrackTags;

	internal static int __PropertyOffset_bIsEvalDisabled;

	internal static int __PropertyOffset_EvaluationFieldGuid;

	internal static int __PropertyOffset_EvaluationField;

	private FMovieSceneTrackEvaluationField? _EvaluationField;

	public TArray<FName> TrackTags
	{
		get
		{
			FastCheckIsValid();
			return _TrackTags ?? (_TrackTags = new TArray<FName>(NativePtr + __PropertyOffset_TrackTags, this));
		}
		set
		{
			TrackTags.CopyAssign(value);
		}
	}

	public unsafe bool bIsEvalDisabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsEvalDisabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsEvalDisabled) = value;
		}
	}

	public unsafe FGuid EvaluationFieldGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_EvaluationFieldGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_EvaluationFieldGuid) = value;
		}
	}

	public FMovieSceneTrackEvaluationField EvaluationField
	{
		get
		{
			FastCheckIsValid();
			return _EvaluationField ?? (_EvaluationField = new FMovieSceneTrackEvaluationField(NativePtr + __PropertyOffset_EvaluationField, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneTrackEvaluationField.StaticStruct(), NativePtr + __PropertyOffset_EvaluationField, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UMovieSceneTrack()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneTrack");
	}

	protected UMovieSceneTrack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMovieSceneTrack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
