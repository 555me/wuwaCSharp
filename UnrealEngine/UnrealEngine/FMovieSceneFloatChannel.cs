#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneFloatChannel")]
[UnrealStructLayout(160, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 160)]
public class FMovieSceneFloatChannel : FMovieSceneChannel, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneFloatChannel";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PreInfinityExtrap;

	internal static int __PropertyOffset_PostInfinityExtrap;

	internal static int __PropertyOffset_Times;

	private TArray<FFrameNumber>? _Times;

	internal static int __PropertyOffset_Values;

	private TArray<FMovieSceneFloatValue>? _Values;

	internal static int __PropertyOffset_DefaultValue;

	internal static int __PropertyOffset_bHasDefaultValue;

	internal static int __PropertyOffset_TickResolution;

	public unsafe TEnumAsByte<ERichCurveExtrapolation> PreInfinityExtrap
	{
		get
		{
			return *(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PreInfinityExtrap);
		}
		set
		{
			*(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PreInfinityExtrap) = value;
		}
	}

	public unsafe TEnumAsByte<ERichCurveExtrapolation> PostInfinityExtrap
	{
		get
		{
			return *(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PostInfinityExtrap);
		}
		set
		{
			*(TEnumAsByte<ERichCurveExtrapolation>*)(NativePtr + __PropertyOffset_PostInfinityExtrap) = value;
		}
	}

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

	public TArray<FMovieSceneFloatValue> Values
	{
		get
		{
			FastCheckIsValid();
			return _Values ?? (_Values = new TArray<FMovieSceneFloatValue>(NativePtr + __PropertyOffset_Values, MemoryOwner ?? this));
		}
		set
		{
			Values.CopyAssign(value);
		}
	}

	public unsafe float DefaultValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultValue) = value;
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

	public unsafe FFrameRate TickResolution
	{
		get
		{
			return *(FFrameRate*)(NativePtr + __PropertyOffset_TickResolution);
		}
		set
		{
			*(FFrameRate*)(NativePtr + __PropertyOffset_TickResolution) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneFloatChannel", ref _ScriptStructPtr);
	}

	public FMovieSceneFloatChannel()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneFloatChannel(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneFloatChannel(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneFloatChannel(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneFloatChannel(Pointer, MemoryOwner);
	}
}
