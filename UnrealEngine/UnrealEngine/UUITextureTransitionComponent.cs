using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextureTransitionComponent")]
[UnrealStructLayout(968, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 968)]
public class UUITextureTransitionComponent : UUITransitionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextureTransitionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUITextureTransitionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUITextureTransitionComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetStateTexture(EUISelectableSelectionState State, UTexture? NewTexture)
	{
		__SetStateTexture_Internal(NativePtr, State, NewTexture?.NativePtr ?? IntPtr.Zero);
	}

	public void SetAllStateTexture(UTexture? NewTexture)
	{
		__SetAllStateTexture_Internal(NativePtr, NewTexture?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStateTexture_Internal(nint @this, EUISelectableSelectionState State, nint NewTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllStateTexture_Internal(nint @this, nint NewTexture);

	static UUITextureTransitionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextureTransitionComponent");
	}

	protected UUITextureTransitionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
