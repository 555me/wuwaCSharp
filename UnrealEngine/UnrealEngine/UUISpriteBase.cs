using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISpriteBase")]
[UnrealStructLayout(2240, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2240)]
public abstract class UUISpriteBase : UUIBatchGeometryRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISpriteBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_sprite;

	internal static int __PropertyOffset_bNotUseDynamicSpriteAtlas;

	public unsafe ULGUISpriteData_BaseObject? sprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_sprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_sprite), value);
		}
	}

	public unsafe bool bNotUseDynamicSpriteAtlas
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNotUseDynamicSpriteAtlas);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNotUseDynamicSpriteAtlas) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetSprite(ULGUISpriteData_BaseObject? newSprite, bool setSize = true)
	{
		__SetSprite_Internal(NativePtr, newSprite?.NativePtr ?? IntPtr.Zero, setSize);
	}

	public void SetSizeFromSpriteData()
	{
		__SetSizeFromSpriteData_Internal(NativePtr);
	}

	public ULGUISpriteData_BaseObject? GetSprite()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUISpriteData_BaseObject>(__GetSprite_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSprite_Internal(nint @this, nint newSprite, bool setSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSizeFromSpriteData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSprite_Internal(nint @this);

	static UUISpriteBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISpriteBase");
	}

	protected UUISpriteBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUISpriteBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
