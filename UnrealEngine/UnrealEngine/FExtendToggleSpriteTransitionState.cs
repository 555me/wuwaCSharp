#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.ExtendToggleSpriteTransitionState")]
[UnrealStructLayout(440, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 440)]
public class FExtendToggleSpriteTransitionState : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.ExtendToggleSpriteTransitionState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_UnCheckedUnHoverState;

	private FSpriteTransitionOfState? _UnCheckedUnHoverState;

	internal static int __PropertyOffset_UnCheckedHoverState;

	private FSpriteTransitionOfState? _UnCheckedHoverState;

	internal static int __PropertyOffset_UnCheckedPressedState;

	private FSpriteTransitionOfState? _UnCheckedPressedState;

	internal static int __PropertyOffset_CheckedUnHoverState;

	private FSpriteTransitionOfState? _CheckedUnHoverState;

	internal static int __PropertyOffset_CheckedHoverState;

	private FSpriteTransitionOfState? _CheckedHoverState;

	internal static int __PropertyOffset_CheckedPressedState;

	private FSpriteTransitionOfState? _CheckedPressedState;

	internal static int __PropertyOffset_UnDetermineUnHoverState;

	private FSpriteTransitionOfState? _UnDetermineUnHoverState;

	internal static int __PropertyOffset_UnDetermineHoverState;

	private FSpriteTransitionOfState? _UnDetermineHoverState;

	internal static int __PropertyOffset_UnDeterminePressedState;

	private FSpriteTransitionOfState? _UnDeterminePressedState;

	public FSpriteTransitionOfState UnCheckedUnHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnCheckedUnHoverState ?? (_UnCheckedUnHoverState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_UnCheckedUnHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_UnCheckedUnHoverState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState UnCheckedHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnCheckedHoverState ?? (_UnCheckedHoverState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_UnCheckedHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_UnCheckedHoverState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState UnCheckedPressedState
	{
		get
		{
			FastCheckIsValid();
			return _UnCheckedPressedState ?? (_UnCheckedPressedState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_UnCheckedPressedState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_UnCheckedPressedState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState CheckedUnHoverState
	{
		get
		{
			FastCheckIsValid();
			return _CheckedUnHoverState ?? (_CheckedUnHoverState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_CheckedUnHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_CheckedUnHoverState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState CheckedHoverState
	{
		get
		{
			FastCheckIsValid();
			return _CheckedHoverState ?? (_CheckedHoverState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_CheckedHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_CheckedHoverState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState CheckedPressedState
	{
		get
		{
			FastCheckIsValid();
			return _CheckedPressedState ?? (_CheckedPressedState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_CheckedPressedState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_CheckedPressedState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState UnDetermineUnHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnDetermineUnHoverState ?? (_UnDetermineUnHoverState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_UnDetermineUnHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_UnDetermineUnHoverState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState UnDetermineHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnDetermineHoverState ?? (_UnDetermineHoverState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_UnDetermineHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_UnDetermineHoverState, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState UnDeterminePressedState
	{
		get
		{
			FastCheckIsValid();
			return _UnDeterminePressedState ?? (_UnDeterminePressedState = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_UnDeterminePressedState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_UnDeterminePressedState, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.ExtendToggleSpriteTransitionState", ref _ScriptStructPtr);
	}

	public FExtendToggleSpriteTransitionState()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FExtendToggleSpriteTransitionState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FExtendToggleSpriteTransitionState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FExtendToggleSpriteTransitionState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FExtendToggleSpriteTransitionState(Pointer, MemoryOwner);
	}
}
