#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SlotAnimationTrack")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FSlotAnimationTrack : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SlotAnimationTrack";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SlotName;

	internal static int __PropertyOffset_AnimTrack;

	private FAnimTrack? _AnimTrack;

	public unsafe FName SlotName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SlotName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SlotName) = value;
		}
	}

	public FAnimTrack AnimTrack
	{
		get
		{
			FastCheckIsValid();
			return _AnimTrack ?? (_AnimTrack = new FAnimTrack(NativePtr + __PropertyOffset_AnimTrack, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FAnimTrack.StaticStruct(), NativePtr + __PropertyOffset_AnimTrack, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SlotAnimationTrack", ref _ScriptStructPtr);
	}

	public FSlotAnimationTrack()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSlotAnimationTrack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSlotAnimationTrack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSlotAnimationTrack(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSlotAnimationTrack(Pointer, MemoryOwner);
	}
}
