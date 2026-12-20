#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimTrack")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FAnimTrack : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.AnimTrack";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AnimSegments;

	private TArray<FAnimSegment>? _AnimSegments;

	public TArray<FAnimSegment> AnimSegments
	{
		get
		{
			FastCheckIsValid();
			return _AnimSegments ?? (_AnimSegments = new TArray<FAnimSegment>(NativePtr + __PropertyOffset_AnimSegments, MemoryOwner ?? this));
		}
		set
		{
			AnimSegments.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.AnimTrack", ref _ScriptStructPtr);
	}

	public FAnimTrack()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnimTrack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnimTrack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnimTrack(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnimTrack(Pointer, MemoryOwner);
	}
}
