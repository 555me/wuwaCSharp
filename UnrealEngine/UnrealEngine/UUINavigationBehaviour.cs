using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UINavigationBehaviour")]
[UnrealStructLayout(280, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 280)]
public class UUINavigationBehaviour : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OnNotifyNavigationSelectBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint eventData;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OnNotifyNavigationEnterBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint eventData;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnCheckLoopScrollChangeNavigationBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnCheckCanSetNavigationBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/LGUI.UINavigationBehaviour";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LoopScrollViewGridIndex;

	public unsafe int LoopScrollViewGridIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LoopScrollViewGridIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LoopScrollViewGridIndex) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUINavigationBehaviour()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUINavigationBehaviour(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void OnNotifyNotInteractiveBP()
	{
		__OnNotifyNotInteractiveBP_Internal(NativePtr);
	}

	public virtual void OnNotifyNavigationSelectBP(ULGUIPointerEventData? eventData)
	{
		__OnNotifyNavigationSelectBP_Internal(NativePtr, eventData?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void OnNotifyNavigationEnterBP(ULGUIPointerEventData? eventData)
	{
		__OnNotifyNavigationEnterBP_Internal(NativePtr, eventData?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void OnNotifyInteractiveBP()
	{
		__OnNotifyInteractiveBP_Internal(NativePtr);
	}

	public virtual bool OnCheckLoopScrollChangeNavigationBP()
	{
		return __OnCheckLoopScrollChangeNavigationBP_Internal(NativePtr);
	}

	public virtual bool OnCheckCanSetNavigationBP()
	{
		return __OnCheckCanSetNavigationBP_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNotifyNotInteractiveBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNotifyNavigationSelectBP_Internal(nint @this, nint eventData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNotifyNavigationEnterBP_Internal(nint @this, nint eventData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNotifyInteractiveBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OnCheckLoopScrollChangeNavigationBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OnCheckCanSetNavigationBP_Internal(nint @this);

	static UUINavigationBehaviour()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UINavigationBehaviour");
	}

	protected UUINavigationBehaviour(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
