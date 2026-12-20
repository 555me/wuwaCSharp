using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneFloatValue")]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 28)]
public class FMovieSceneFloatValue : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneFloatValue";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Value;

	internal static int __PropertyOffset_InterpMode;

	internal static int __PropertyOffset_TangentMode;

	internal static int __PropertyOffset_PaddingByte;

	public unsafe float Value
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Value);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Value) = value;
		}
	}

	public unsafe TEnumAsByte<ERichCurveInterpMode> InterpMode
	{
		get
		{
			return *(TEnumAsByte<ERichCurveInterpMode>*)(NativePtr + __PropertyOffset_InterpMode);
		}
		set
		{
			*(TEnumAsByte<ERichCurveInterpMode>*)(NativePtr + __PropertyOffset_InterpMode) = value;
		}
	}

	public unsafe TEnumAsByte<ERichCurveTangentMode> TangentMode
	{
		get
		{
			return *(TEnumAsByte<ERichCurveTangentMode>*)(NativePtr + __PropertyOffset_TangentMode);
		}
		set
		{
			*(TEnumAsByte<ERichCurveTangentMode>*)(NativePtr + __PropertyOffset_TangentMode) = value;
		}
	}

	public unsafe byte PaddingByte
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_PaddingByte);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_PaddingByte) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneFloatValue", ref _ScriptStructPtr);
	}

	public FMovieSceneFloatValue()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneFloatValue(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneFloatValue(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneFloatValue(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneFloatValue(Pointer, MemoryOwner);
	}
}
