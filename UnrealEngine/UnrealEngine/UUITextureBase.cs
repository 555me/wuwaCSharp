using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextureBase")]
[UnrealStructLayout(2272, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2272)]
public abstract class UUITextureBase : UUIBatchGeometryRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextureBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_texture;

	public unsafe UTexture? texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_texture), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetTexture(UTexture? newTexture)
	{
		__SetTexture_Internal(NativePtr, newTexture?.NativePtr ?? IntPtr.Zero);
	}

	public void SetSizeFromTexture()
	{
		__SetSizeFromTexture_Internal(NativePtr);
	}

	public unsafe void SetDynamicAtlasTextureAsync(string InAtlasTag, FSoftObjectPath? InSoftObjectPath)
	{
		FString InAtlasTag2 = FString.AllocTemp(InAtlasTag);
		__SetDynamicAtlasTextureAsync_Internal(NativePtr, in InAtlasTag2, (InSoftObjectPath ?? new FSoftObjectPath()).NativePtr);
		FString.NativeDestruct(&InAtlasTag2);
	}

	public UTexture? GetTexture()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture>(__GetTexture_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTexture_Internal(nint @this, nint newTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSizeFromTexture_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDynamicAtlasTextureAsync_Internal(nint @this, in FString InAtlasTag, nint InSoftObjectPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTexture_Internal(nint @this);

	static UUITextureBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextureBase");
	}

	protected UUITextureBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUITextureBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
