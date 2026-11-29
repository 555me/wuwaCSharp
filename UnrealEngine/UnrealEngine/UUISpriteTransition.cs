#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISpriteTransition")]
[UnrealStructLayout(944, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 944)]
public class UUISpriteTransition : UUITransitionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISpriteTransition";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransitionInfo;

	private FSpriteTransitionInfo? _TransitionInfo;

	internal static int __PropertyOffset_ColorTweener;

	public FSpriteTransitionInfo TransitionInfo
	{
		get
		{
			FastCheckIsValid();
			return _TransitionInfo ?? (_TransitionInfo = new FSpriteTransitionInfo(NativePtr + __PropertyOffset_TransitionInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSpriteTransitionInfo.StaticStruct(), NativePtr + __PropertyOffset_TransitionInfo, value.NativePtr);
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

	public UUISpriteTransition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISpriteTransition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetStateSprite(EUISelectableSelectionState State, ULGUISpriteData_BaseObject? NewSprite)
	{
		__SetStateSprite_Internal(NativePtr, State, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	public void SetAllTransitionSprite(ULGUISpriteData_BaseObject? NewSprite)
	{
		__SetAllTransitionSprite_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStateSprite_Internal(nint @this, EUISelectableSelectionState State, nint NewSprite);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllTransitionSprite_Internal(nint @this, nint NewSprite);

	static UUISpriteTransition()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISpriteTransition");
	}

	protected UUISpriteTransition(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
