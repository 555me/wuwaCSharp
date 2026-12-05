using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIMultiTemplateLayout")]
[UnrealStructLayout(480, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public class UUIMultiTemplateLayout : UUILayoutWithAnimation, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIMultiTemplateLayout";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Padding;

	internal static int __PropertyOffset_Spacing;

	internal static int __PropertyOffset_SizeFitToChildren;

	internal static int __PropertyOffset_bAutoAdjustScale;

	public unsafe FMargin Padding
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_Padding);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_Padding) = value;
		}
	}

	public unsafe FVector2D Spacing
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Spacing);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Spacing) = value;
		}
	}

	public unsafe bool SizeFitToChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SizeFitToChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SizeFitToChildren) = value;
		}
	}

	public unsafe bool bAutoAdjustScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoAdjustScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoAdjustScale) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIMultiTemplateLayout()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIMultiTemplateLayout(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSpacing(FVector2D value)
	{
		__SetSpacing_Internal(NativePtr, value);
	}

	public void SetSizeFitToChildren(bool Value)
	{
		__SetSizeFitToChildren_Internal(NativePtr, Value);
	}

	public void SetPadding(FMargin value)
	{
		__SetPadding_Internal(NativePtr, value);
	}

	public void SetAutoAdjustScale(bool Value)
	{
		__SetAutoAdjustScale_Internal(NativePtr, Value);
	}

	public FVector2D GetSpacing()
	{
		return __GetSpacing_Internal(NativePtr);
	}

	public bool GetSizeFitToChildren()
	{
		return __GetSizeFitToChildren_Internal(NativePtr);
	}

	public FMargin GetPadding()
	{
		return __GetPadding_Internal(NativePtr);
	}

	public bool GetAutoAdjustScale()
	{
		return __GetAutoAdjustScale_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpacing_Internal(nint @this, FVector2D value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSizeFitToChildren_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPadding_Internal(nint @this, FMargin value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoAdjustScale_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetSpacing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetSizeFitToChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetPadding_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAutoAdjustScale_Internal(nint @this);

	static UUIMultiTemplateLayout()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIMultiTemplateLayout");
	}

	protected UUIMultiTemplateLayout(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
