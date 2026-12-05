using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.CanvasPanel")]
[UnrealStructLayout(696, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 696)]
public class UCanvasPanel : UPanelWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.CanvasPanel";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCanvasPanel()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCanvasPanel(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public UCanvasPanelSlot? AddChildToCanvas(UWidget? Content)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCanvasPanelSlot>(__AddChildToCanvas_Internal(NativePtr, Content?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddChildToCanvas_Internal(nint @this, nint Content);

	static UCanvasPanel()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.CanvasPanel");
	}

	protected UCanvasPanel(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
