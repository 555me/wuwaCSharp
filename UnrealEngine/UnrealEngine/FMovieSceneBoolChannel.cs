#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneBoolChannel")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 144)]
public class FMovieSceneBoolChannel : FMovieSceneChannel, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneBoolChannel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Times;

	private TArray<FFrameNumber>? _Times;

	internal static int __PropertyOffset_DefaultValue;

	internal static int __PropertyOffset_bHasDefaultValue;

	internal static int __PropertyOffset_Values;

	private TArray<bool>? _Values;

	public TArray<FFrameNumber> Times
	{
		get
		{
			FastCheckIsValid();
			return _Times ?? (_Times = new TArray<FFrameNumber>(NativePtr + __PropertyOffset_Times, MemoryOwner ?? this));
		}
		set
		{
			Times.CopyAssign(value);
		}
	}

	public unsafe bool DefaultValue
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DefaultValue);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DefaultValue) = value;
		}
	}

	public unsafe bool bHasDefaultValue
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasDefaultValue);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasDefaultValue) = value;
		}
	}

	public TArray<bool> Values
	{
		get
		{
			FastCheckIsValid();
			return _Values ?? (_Values = new TArray<bool>(NativePtr + __PropertyOffset_Values, MemoryOwner ?? this));
		}
		set
		{
			Values.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneBoolChannel", ref _ScriptStructPtr);
	}

	public FMovieSceneBoolChannel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneBoolChannel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneBoolChannel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneBoolChannel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneBoolChannel(Pointer, MemoryOwner);
	}
}
