using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIGeometryModifierWithRenderableBase")]
[UnrealStructLayout(264, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 264)]
public abstract class UUIGeometryModifierWithRenderableBase : UUIGeometryModifierBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIGeometryModifierWithRenderableBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseCustomMaterial;

	internal static int __PropertyOffset_customMaterial;

	public unsafe bool bUseCustomMaterial
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseCustomMaterial);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseCustomMaterial) = value;
		}
	}

	public unsafe UMaterialInterface? customMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_customMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_customMaterial), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetUseCustomMaterial(bool newValue)
	{
		__SetUseCustomMaterial_Internal(NativePtr, newValue);
	}

	public void SetCustomMaterial(UMaterialInterface? newMaterial)
	{
		__SetCustomMaterial_Internal(NativePtr, newMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public bool GetUseCustomMaterial()
	{
		return __GetUseCustomMaterial_Internal(NativePtr);
	}

	public UMaterialInterface? GetCustomMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetCustomMaterial_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseCustomMaterial_Internal(nint @this, bool newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomMaterial_Internal(nint @this, nint newMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetUseCustomMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCustomMaterial_Internal(nint @this);

	static UUIGeometryModifierWithRenderableBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIGeometryModifierWithRenderableBase");
	}

	protected UUIGeometryModifierWithRenderableBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUIGeometryModifierWithRenderableBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
