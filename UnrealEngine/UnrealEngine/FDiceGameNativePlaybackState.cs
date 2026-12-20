using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.DiceGameNativePlaybackState")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FDiceGameNativePlaybackState : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMagicDice.DiceGameNativePlaybackState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bValid;

	internal static int __PropertyOffset_AppliedFrame;

	internal static int __PropertyOffset_Receipt;

	internal static int __PropertyOffset_bInitialAppearance;

	internal static int __PropertyOffset_bMoving;

	internal static int __PropertyOffset_bRollReady;

	internal static int __PropertyOffset_bShaking;

	internal static int __PropertyOffset_bShakeRising;

	internal static int __PropertyOffset_bSettled;

	internal static int __PropertyOffset_bArranged;

	internal static int __PropertyOffset_bPoseFinished;

	internal static int __PropertyOffset_bVisualsReady;

	internal static int __PropertyOffset_bVisualsFailed;

	internal static int __PropertyOffset_bAddedAppeared;

	internal static int __PropertyOffset_bRemoveFinished;

	internal static int __PropertyOffset_Error;

	public unsafe bool bValid
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bValid);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bValid) = value;
		}
	}

	public unsafe long AppliedFrame
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_AppliedFrame);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_AppliedFrame) = value;
		}
	}

	public unsafe long Receipt
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_Receipt);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_Receipt) = value;
		}
	}

	public unsafe bool bInitialAppearance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInitialAppearance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInitialAppearance) = value;
		}
	}

	public unsafe bool bMoving
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMoving);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMoving) = value;
		}
	}

	public unsafe bool bRollReady
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRollReady);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRollReady) = value;
		}
	}

	public unsafe bool bShaking
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShaking);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShaking) = value;
		}
	}

	public unsafe bool bShakeRising
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShakeRising);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShakeRising) = value;
		}
	}

	public unsafe bool bSettled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSettled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSettled) = value;
		}
	}

	public unsafe bool bArranged
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bArranged);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bArranged) = value;
		}
	}

	public unsafe bool bPoseFinished
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPoseFinished);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPoseFinished) = value;
		}
	}

	public unsafe bool bVisualsReady
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bVisualsReady);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bVisualsReady) = value;
		}
	}

	public unsafe bool bVisualsFailed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bVisualsFailed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bVisualsFailed) = value;
		}
	}

	public unsafe bool bAddedAppeared
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAddedAppeared);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAddedAppeared) = value;
		}
	}

	public unsafe bool bRemoveFinished
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRemoveFinished);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRemoveFinished) = value;
		}
	}

	public unsafe int Error
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Error);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Error) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMagicDice.DiceGameNativePlaybackState", ref _ScriptStructPtr);
	}

	public FDiceGameNativePlaybackState()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FDiceGameNativePlaybackState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDiceGameNativePlaybackState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FDiceGameNativePlaybackState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FDiceGameNativePlaybackState(Pointer, MemoryOwner);
	}
}
