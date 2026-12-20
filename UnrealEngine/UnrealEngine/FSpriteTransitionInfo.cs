#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.SpriteTransitionInfo")]
[UnrealStructLayout(192, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 192)]
public class FSpriteTransitionInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.SpriteTransitionInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_NormalTransition;

	private FSpriteTransitionOfState? _NormalTransition;

	internal static int __PropertyOffset_HighlightedTransition;

	private FSpriteTransitionOfState? _HighlightedTransition;

	internal static int __PropertyOffset_PressedTransition;

	private FSpriteTransitionOfState? _PressedTransition;

	internal static int __PropertyOffset_DisabledTransition;

	private FSpriteTransitionOfState? _DisabledTransition;

	public FSpriteTransitionOfState NormalTransition
	{
		get
		{
			FastCheckIsValid();
			return _NormalTransition ?? (_NormalTransition = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_NormalTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_NormalTransition, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState HighlightedTransition
	{
		get
		{
			FastCheckIsValid();
			return _HighlightedTransition ?? (_HighlightedTransition = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_HighlightedTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_HighlightedTransition, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState PressedTransition
	{
		get
		{
			FastCheckIsValid();
			return _PressedTransition ?? (_PressedTransition = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_PressedTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_PressedTransition, value.NativePtr);
		}
	}

	public FSpriteTransitionOfState DisabledTransition
	{
		get
		{
			FastCheckIsValid();
			return _DisabledTransition ?? (_DisabledTransition = new FSpriteTransitionOfState(NativePtr + __PropertyOffset_DisabledTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionOfState.StaticStruct(), NativePtr + __PropertyOffset_DisabledTransition, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.SpriteTransitionInfo", ref _ScriptStructPtr);
	}

	public FSpriteTransitionInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSpriteTransitionInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpriteTransitionInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSpriteTransitionInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSpriteTransitionInfo(Pointer, MemoryOwner);
	}
}
