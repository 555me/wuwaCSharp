#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.ExtendToggleTextTransitionState")]
[UnrealStructLayout(368, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 368)]
public class FExtendToggleTextTransitionState : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.ExtendToggleTextTransitionState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_UnCheckUnHoverState;

	private FTextTransitionInfoOfState? _UnCheckUnHoverState;

	internal static int __PropertyOffset_UnCheckHoverState;

	private FTextTransitionInfoOfState? _UnCheckHoverState;

	internal static int __PropertyOffset_UnCheckPressedState;

	private FTextTransitionInfoOfState? _UnCheckPressedState;

	internal static int __PropertyOffset_CheckUnHoverState;

	private FTextTransitionInfoOfState? _CheckUnHoverState;

	internal static int __PropertyOffset_CheckHoverState;

	private FTextTransitionInfoOfState? _CheckHoverState;

	internal static int __PropertyOffset_CheckPressedState;

	private FTextTransitionInfoOfState? _CheckPressedState;

	internal static int __PropertyOffset_UnDetermineUnHoverState;

	private FTextTransitionInfoOfState? _UnDetermineUnHoverState;

	internal static int __PropertyOffset_UnDetermineHoverState;

	private FTextTransitionInfoOfState? _UnDetermineHoverState;

	internal static int __PropertyOffset_UnDeterminePressedState;

	private FTextTransitionInfoOfState? _UnDeterminePressedState;

	public FTextTransitionInfoOfState UnCheckUnHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnCheckUnHoverState ?? (_UnCheckUnHoverState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_UnCheckUnHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_UnCheckUnHoverState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState UnCheckHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnCheckHoverState ?? (_UnCheckHoverState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_UnCheckHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_UnCheckHoverState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState UnCheckPressedState
	{
		get
		{
			FastCheckIsValid();
			return _UnCheckPressedState ?? (_UnCheckPressedState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_UnCheckPressedState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_UnCheckPressedState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState CheckUnHoverState
	{
		get
		{
			FastCheckIsValid();
			return _CheckUnHoverState ?? (_CheckUnHoverState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_CheckUnHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_CheckUnHoverState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState CheckHoverState
	{
		get
		{
			FastCheckIsValid();
			return _CheckHoverState ?? (_CheckHoverState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_CheckHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_CheckHoverState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState CheckPressedState
	{
		get
		{
			FastCheckIsValid();
			return _CheckPressedState ?? (_CheckPressedState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_CheckPressedState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_CheckPressedState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState UnDetermineUnHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnDetermineUnHoverState ?? (_UnDetermineUnHoverState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_UnDetermineUnHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_UnDetermineUnHoverState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState UnDetermineHoverState
	{
		get
		{
			FastCheckIsValid();
			return _UnDetermineHoverState ?? (_UnDetermineHoverState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_UnDetermineHoverState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_UnDetermineHoverState, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState UnDeterminePressedState
	{
		get
		{
			FastCheckIsValid();
			return _UnDeterminePressedState ?? (_UnDeterminePressedState = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_UnDeterminePressedState, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_UnDeterminePressedState, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.ExtendToggleTextTransitionState", ref _ScriptStructPtr);
	}

	public FExtendToggleTextTransitionState()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FExtendToggleTextTransitionState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FExtendToggleTextTransitionState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FExtendToggleTextTransitionState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FExtendToggleTextTransitionState(Pointer, MemoryOwner);
	}
}
