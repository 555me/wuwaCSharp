using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroBudClimbingHandOffsetParams")]
[UnrealStructLayout(144, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 144)]
public class FKuroBudClimbingHandOffsetParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroBudClimbingHandOffsetParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LeftHand;

	internal static int __PropertyOffset_RightHand;

	internal static int __PropertyOffset_BothHands;

	public unsafe FTransform LeftHand
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_LeftHand);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_LeftHand) = value;
		}
	}

	public unsafe FTransform RightHand
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_RightHand);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_RightHand) = value;
		}
	}

	public unsafe FTransform BothHands
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_BothHands);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_BothHands) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroBudClimbingHandOffsetParams", ref _ScriptStructPtr);
	}

	public FKuroBudClimbingHandOffsetParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBudClimbingHandOffsetParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBudClimbingHandOffsetParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBudClimbingHandOffsetParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBudClimbingHandOffsetParams(Pointer, MemoryOwner);
	}
}
