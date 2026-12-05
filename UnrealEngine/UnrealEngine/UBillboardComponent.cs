using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BillboardComponent")]
[UnrealStructLayout(1680, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1680)]
public class UBillboardComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BillboardComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sprite;

	internal static int __PropertyOffset_bIsScreenSizeScaled;

	internal static byte __PropertyMask_bIsScreenSizeScaled;

	internal static int __PropertyOffset_ScreenSize;

	internal static int __PropertyOffset_U;

	internal static int __PropertyOffset_UL;

	internal static int __PropertyOffset_V;

	internal static int __PropertyOffset_VL;

	public unsafe UTexture2D? Sprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_Sprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Sprite), value);
		}
	}

	public unsafe bool bIsScreenSizeScaled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsScreenSizeScaled) & __PropertyMask_bIsScreenSizeScaled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsScreenSizeScaled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsScreenSizeScaled) & ~__PropertyMask_bIsScreenSizeScaled) | (value ? __PropertyMask_bIsScreenSizeScaled : 0));
		}
	}

	public unsafe float ScreenSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSize) = value;
		}
	}

	public unsafe float U
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_U);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_U) = value;
		}
	}

	public unsafe float UL
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UL);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UL) = value;
		}
	}

	public unsafe float V
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_V);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_V) = value;
		}
	}

	public unsafe float VL
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VL);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VL) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBillboardComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBillboardComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetUV(int NewU, int NewUL, int NewV, int NewVL)
	{
		__SetUV_Internal(NativePtr, NewU, NewUL, NewV, NewVL);
	}

	public void SetSpriteAndUV(UTexture2D? NewSprite, int NewU, int NewUL, int NewV, int NewVL)
	{
		__SetSpriteAndUV_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero, NewU, NewUL, NewV, NewVL);
	}

	public void SetSprite(UTexture2D? NewSprite)
	{
		__SetSprite_Internal(NativePtr, NewSprite?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUV_Internal(nint @this, int NewU, int NewUL, int NewV, int NewVL);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpriteAndUV_Internal(nint @this, nint NewSprite, int NewU, int NewUL, int NewV, int NewVL);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSprite_Internal(nint @this, nint NewSprite);

	static UBillboardComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BillboardComponent");
	}

	protected UBillboardComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
