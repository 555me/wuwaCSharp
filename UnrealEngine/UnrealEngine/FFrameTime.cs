#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.FrameTime")]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 8)]
public class FFrameTime : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.FrameTime";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FrameNumber;

	private FFrameNumber? _FrameNumber;

	internal static int __PropertyOffset_SubFrame;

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

	public unsafe float SubFrame
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SubFrame);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SubFrame) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FrameTime", ref _ScriptStructPtr);
	}

	public FFrameTime()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FFrameTime(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FFrameTime(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FFrameTime(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FFrameTime(Pointer, MemoryOwner);
	}
}
