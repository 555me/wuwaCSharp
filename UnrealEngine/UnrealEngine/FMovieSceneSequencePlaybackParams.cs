#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSequencePlaybackParams")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FMovieSceneSequencePlaybackParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneSequencePlaybackParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Frame;

	private FFrameTime? _Frame;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_MarkedFrame;

	internal static int __PropertyOffset_PositionType;

	internal static int __PropertyOffset_UpdateMethod;

	public FFrameTime Frame
	{
		get
		{
			FastCheckIsValid();
			return _Frame ?? (_Frame = new FFrameTime(NativePtr + __PropertyOffset_Frame, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameTime.StaticStruct(), NativePtr + __PropertyOffset_Frame, value.NativePtr);
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public unsafe string MarkedFrame
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MarkedFrame));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MarkedFrame), value);
		}
	}

	public unsafe EMovieScenePositionType PositionType
	{
		get
		{
			return *(EMovieScenePositionType*)(NativePtr + __PropertyOffset_PositionType);
		}
		set
		{
			*(EMovieScenePositionType*)(NativePtr + __PropertyOffset_PositionType) = value;
		}
	}

	public unsafe EUpdatePositionMethod UpdateMethod
	{
		get
		{
			return *(EUpdatePositionMethod*)(NativePtr + __PropertyOffset_UpdateMethod);
		}
		set
		{
			*(EUpdatePositionMethod*)(NativePtr + __PropertyOffset_UpdateMethod) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneSequencePlaybackParams", ref _ScriptStructPtr);
	}

	public FMovieSceneSequencePlaybackParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSequencePlaybackParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSequencePlaybackParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSequencePlaybackParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSequencePlaybackParams(Pointer, MemoryOwner);
	}
}
