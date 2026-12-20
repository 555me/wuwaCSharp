using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.KMDDiceScrambleTarget")]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 12)]
public class FKMDDiceScrambleTarget : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMagicDice.KMDDiceScrambleTarget";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TargetPlayerIndex;

	internal static int __PropertyOffset_TargetPositionIndex;

	internal static int __PropertyOffset_bParticipates;

	public unsafe int TargetPlayerIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TargetPlayerIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TargetPlayerIndex) = value;
		}
	}

	public unsafe int TargetPositionIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TargetPositionIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TargetPositionIndex) = value;
		}
	}

	public unsafe bool bParticipates
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bParticipates);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bParticipates) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMagicDice.KMDDiceScrambleTarget", ref _ScriptStructPtr);
	}

	public FKMDDiceScrambleTarget()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKMDDiceScrambleTarget(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKMDDiceScrambleTarget(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKMDDiceScrambleTarget(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKMDDiceScrambleTarget(Pointer, MemoryOwner);
	}
}
