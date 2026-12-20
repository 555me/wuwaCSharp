#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.TextTransitionInfo")]
[UnrealStructLayout(160, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 160)]
public class FTextTransitionInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.TextTransitionInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_NormalTransition;

	private FTextTransitionInfoOfState? _NormalTransition;

	internal static int __PropertyOffset_HighlightedTransition;

	private FTextTransitionInfoOfState? _HighlightedTransition;

	internal static int __PropertyOffset_PressedTransition;

	private FTextTransitionInfoOfState? _PressedTransition;

	internal static int __PropertyOffset_DisabledTransition;

	private FTextTransitionInfoOfState? _DisabledTransition;

	public FTextTransitionInfoOfState NormalTransition
	{
		get
		{
			FastCheckIsValid();
			return _NormalTransition ?? (_NormalTransition = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_NormalTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_NormalTransition, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState HighlightedTransition
	{
		get
		{
			FastCheckIsValid();
			return _HighlightedTransition ?? (_HighlightedTransition = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_HighlightedTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_HighlightedTransition, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState PressedTransition
	{
		get
		{
			FastCheckIsValid();
			return _PressedTransition ?? (_PressedTransition = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_PressedTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_PressedTransition, value.NativePtr);
		}
	}

	public FTextTransitionInfoOfState DisabledTransition
	{
		get
		{
			FastCheckIsValid();
			return _DisabledTransition ?? (_DisabledTransition = new FTextTransitionInfoOfState(NativePtr + __PropertyOffset_DisabledTransition, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfoOfState.StaticStruct(), NativePtr + __PropertyOffset_DisabledTransition, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.TextTransitionInfo", ref _ScriptStructPtr);
	}

	public FTextTransitionInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTextTransitionInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTextTransitionInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTextTransitionInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTextTransitionInfo(Pointer, MemoryOwner);
	}
}
