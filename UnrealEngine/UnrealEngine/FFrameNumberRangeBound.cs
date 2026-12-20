#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.FrameNumberRangeBound")]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 8)]
public class FFrameNumberRangeBound : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.FrameNumberRangeBound";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_Value;

	private FFrameNumber? _Value;

	public unsafe TEnumAsByte<ERangeBoundTypes> Type
	{
		get
		{
			return *(TEnumAsByte<ERangeBoundTypes>*)(NativePtr + __PropertyOffset_Type);
		}
		set
		{
			*(TEnumAsByte<ERangeBoundTypes>*)(NativePtr + __PropertyOffset_Type) = value;
		}
	}

	public FFrameNumber Value
	{
		get
		{
			FastCheckIsValid();
			return _Value ?? (_Value = new FFrameNumber(NativePtr + __PropertyOffset_Value, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FFrameNumber.StaticStruct(), NativePtr + __PropertyOffset_Value, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FrameNumberRangeBound", ref _ScriptStructPtr);
	}

	public FFrameNumberRangeBound()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FFrameNumberRangeBound(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FFrameNumberRangeBound(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FFrameNumberRangeBound(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FFrameNumberRangeBound(Pointer, MemoryOwner);
	}
}
