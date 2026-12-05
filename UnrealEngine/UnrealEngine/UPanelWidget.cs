#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.PanelWidget")]
[UnrealStructLayout(680, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 680)]
public abstract class UPanelWidget : UWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.PanelWidget";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Slots;

	private TArray<UPanelSlot>? _Slots;

	public TArray<UPanelSlot> Slots
	{
		get
		{
			FastCheckIsValid();
			return _Slots ?? (_Slots = new TArray<UPanelSlot>(NativePtr + __PropertyOffset_Slots, this));
		}
		set
		{
			Slots.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public bool RemoveChildAt(int Index)
	{
		return __RemoveChildAt_Internal(NativePtr, Index);
	}

	public bool RemoveChild(UWidget? Content)
	{
		return __RemoveChild_Internal(NativePtr, Content?.NativePtr ?? IntPtr.Zero);
	}

	public bool HasChild(UWidget? Content)
	{
		return __HasChild_Internal(NativePtr, Content?.NativePtr ?? IntPtr.Zero);
	}

	public bool HasAnyChildren()
	{
		return __HasAnyChildren_Internal(NativePtr);
	}

	public int GetChildrenCount()
	{
		return __GetChildrenCount_Internal(NativePtr);
	}

	public int GetChildIndex(UWidget? Content)
	{
		return __GetChildIndex_Internal(NativePtr, Content?.NativePtr ?? IntPtr.Zero);
	}

	public UWidget? GetChildAt(int Index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWidget>(__GetChildAt_Internal(NativePtr, Index));
	}

	public TArray<UWidget> GetAllChildren()
	{
		return new TArray<UWidget>(__GetAllChildren_Internal(NativePtr), null);
	}

	public void ClearChildren()
	{
		__ClearChildren_Internal(NativePtr);
	}

	public UPanelSlot? AddChild(UWidget? Content)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPanelSlot>(__AddChild_Internal(NativePtr, Content?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveChildAt_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveChild_Internal(nint @this, nint Content);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasChild_Internal(nint @this, nint Content);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnyChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetChildrenCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetChildIndex_Internal(nint @this, nint Content);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetChildAt_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddChild_Internal(nint @this, nint Content);

	static UPanelWidget()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.PanelWidget");
	}

	protected UPanelWidget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UPanelWidget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
