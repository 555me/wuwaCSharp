#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendToggleTextureTransition")]
[UnrealStructLayout(1000, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1000)]
public class UUIExtendToggleTextureTransition : UUIExtendToggleTransitionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendToggleTextureTransition";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransitionColors;

	private FExtendToggleColorTransition? _TransitionColors;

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIExtendToggleTextureTransition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIExtendToggleTextureTransition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTargetStateTexture(EToggleTransitionState State, UTexture? Texture, bool ForceNoTriggerOnChange = false)
	{
		__SetTargetStateTexture_Internal(NativePtr, State, Texture?.NativePtr ?? IntPtr.Zero, ForceNoTriggerOnChange);
	}

	public void SetAllTransitionStateTexture(UTexture? Texture)
	{
		__SetAllTransitionStateTexture_Internal(NativePtr, Texture?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetStateTexture_Internal(nint @this, EToggleTransitionState State, nint Texture, bool ForceNoTriggerOnChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllTransitionStateTexture_Internal(nint @this, nint Texture);

	static UUIExtendToggleTextureTransition()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendToggleTextureTransition");
	}

	protected UUIExtendToggleTextureTransition(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
