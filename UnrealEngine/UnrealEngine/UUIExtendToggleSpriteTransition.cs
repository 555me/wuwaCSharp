#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendToggleSpriteTransition")]
[UnrealStructLayout(936, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 936)]
public class UUIExtendToggleSpriteTransition : UUIExtendToggleTransitionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendToggleSpriteTransition";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransitionColors;

	private FExtendToggleColorTransition? _TransitionColors;

	internal static int __PropertyOffset_TransitionState;

	private FExtendToggleSpriteTransitionState? _TransitionState;

	internal static int __PropertyOffset_ColorTweener;

	public FExtendToggleColorTransition TransitionColors
	{
		get
		{
			FastCheckIsValid();
			return _TransitionColors ?? (_TransitionColors = new FExtendToggleColorTransition(NativePtr + __PropertyOffset_TransitionColors, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FExtendToggleColorTransition.StaticStruct(), NativePtr + __PropertyOffset_TransitionColors, value.NativePtr);
		}
	}

	public FExtendToggleSpriteTransitionState TransitionState
	{
		get
		{
			FastCheckIsValid();
			return _TransitionState ?? (_TransitionState = new FExtendToggleSpriteTransitionState(NativePtr + __PropertyOffset_TransitionState, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FExtendToggleSpriteTransitionState.StaticStruct(), NativePtr + __PropertyOffset_TransitionState, value.NativePtr);
		}
	}

	public unsafe ULTweener? ColorTweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_ColorTweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ColorTweener), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIExtendToggleSpriteTransition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIExtendToggleSpriteTransition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetStateSprite(EToggleTransitionState State, ULGUISpriteData_BaseObject? NewSprite, bool ForceNoTriggerOnChange = false)
	{
		__SetStateSprite_Internal(NativePtr, State, NewSprite?.NativePtr ?? IntPtr.Zero, ForceNoTriggerOnChange);
	}

	public void SetAllStateSprite(ULGUISpriteData_BaseObject? NewSprite)
	{
		__SetAllStateSprite_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStateSprite_Internal(nint @this, EToggleTransitionState State, nint NewSprite, bool ForceNoTriggerOnChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllStateSprite_Internal(nint @this, nint NewSprite);

	static UUIExtendToggleSpriteTransition()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendToggleSpriteTransition");
	}

	protected UUIExtendToggleSpriteTransition(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
