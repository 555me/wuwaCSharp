using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.ContentWidget")]
[UnrealStructLayout(680, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 680)]
public abstract class UContentWidget : UPanelWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.ContentWidget";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPanelSlot? SetContent(UWidget? Content)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPanelSlot>(__SetContent_Internal(NativePtr, Content?.NativePtr ?? IntPtr.Zero));
	}

	public UPanelSlot? GetContentSlot()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPanelSlot>(__GetContentSlot_Internal(NativePtr));
	}

	public UWidget? GetContent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWidget>(__GetContent_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetContent_Internal(nint @this, nint Content);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetContentSlot_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetContent_Internal(nint @this);

	static UContentWidget()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.ContentWidget");
	}

	protected UContentWidget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UContentWidget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
