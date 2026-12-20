#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.FrameNumberRange")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FFrameNumberRange : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.FrameNumberRange";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LowerBound;

	private FFrameNumberRangeBound? _LowerBound;

	internal static int __PropertyOffset_UpperBound;

	private FFrameNumberRangeBound? _UpperBound;

	public FFrameNumberRangeBound LowerBound
	{
		get
		{
			FastCheckIsValid();
			return _LowerBound ?? (_LowerBound = new FFrameNumberRangeBound(NativePtr + __PropertyOffset_LowerBound, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumberRangeBound.StaticStruct(), NativePtr + __PropertyOffset_LowerBound, value.NativePtr);
		}
	}

	public FFrameNumberRangeBound UpperBound
	{
		get
		{
			FastCheckIsValid();
			return _UpperBound ?? (_UpperBound = new FFrameNumberRangeBound(NativePtr + __PropertyOffset_UpperBound, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumberRangeBound.StaticStruct(), NativePtr + __PropertyOffset_UpperBound, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FrameNumberRange", ref _ScriptStructPtr);
	}

	public FFrameNumberRange()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FFrameNumberRange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FFrameNumberRange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FFrameNumberRange(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FFrameNumberRange(Pointer, MemoryOwner);
	}
}
