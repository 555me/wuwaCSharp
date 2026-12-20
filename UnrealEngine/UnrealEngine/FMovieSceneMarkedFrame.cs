#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneMarkedFrame")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FMovieSceneMarkedFrame : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneMarkedFrame";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FrameNumber;

	private FFrameNumber? _FrameNumber;

	internal static int __PropertyOffset_Label;

	public FFrameNumber FrameNumber
	{
		get
		{
			FastCheckIsValid();
			return _FrameNumber ?? (_FrameNumber = new FFrameNumber(NativePtr + __PropertyOffset_FrameNumber, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_FrameNumber, value.NativePtr);
		}
	}

	public unsafe string Label
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Label));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Label), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneMarkedFrame", ref _ScriptStructPtr);
	}

	public FMovieSceneMarkedFrame()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneMarkedFrame(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneMarkedFrame(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneMarkedFrame(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneMarkedFrame(Pointer, MemoryOwner);
	}
}
