using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIRenderableMask")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UUIRenderableMask : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIRenderableMask";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ClipFeatherNew;

	internal static int __PropertyOffset_ClipRectOffset;

	internal static int __PropertyOffset_ClipTexture;

	internal static int __PropertyOffset_ClipTextureAlpha;

	internal static int __PropertyOffset_bInheritRectClip;

	internal static int __PropertyOffset_bInheritRectClipFull;

	internal static int __PropertyOffset_bFlipClipArea;

	internal static int __PropertyOffset_bEnableSliceBorder;

	internal static int __PropertyOffset_SliceBorder;

	internal static int __PropertyOffset_bScreenSpaceRectClip;

	internal static int __PropertyOffset_bEnableRotationClip;

	public unsafe FMargin ClipFeatherNew
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_ClipFeatherNew);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_ClipFeatherNew) = value;
		}
	}

	public unsafe FMargin ClipRectOffset
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_ClipRectOffset);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_ClipRectOffset) = value;
		}
	}

	public unsafe UTexture? ClipTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_ClipTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ClipTexture), value);
		}
	}

	public unsafe float ClipTextureAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClipTextureAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClipTextureAlpha) = value;
		}
	}

	public unsafe bool bInheritRectClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInheritRectClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInheritRectClip) = value;
		}
	}

	public unsafe bool bInheritRectClipFull
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInheritRectClipFull);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInheritRectClipFull) = value;
		}
	}

	public unsafe bool bFlipClipArea
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFlipClipArea);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFlipClipArea) = value;
		}
	}

	public unsafe bool bEnableSliceBorder
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableSliceBorder);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableSliceBorder) = value;
		}
	}

	public unsafe FVector4 SliceBorder
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_SliceBorder);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_SliceBorder) = value;
		}
	}

	public unsafe bool bScreenSpaceRectClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bScreenSpaceRectClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bScreenSpaceRectClip) = value;
		}
	}

	public unsafe bool bEnableRotationClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableRotationClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableRotationClip) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIRenderableMask()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIRenderableMask(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetClipTexture(UTexture? NewClipTexture)
	{
		__SetClipTexture_Internal(NativePtr, NewClipTexture?.NativePtr ?? IntPtr.Zero);
	}

	public UTexture? GetClipTexture()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture>(__GetClipTexture_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClipTexture_Internal(nint @this, nint NewClipTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetClipTexture_Internal(nint @this);

	static UUIRenderableMask()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIRenderableMask");
	}

	protected UUIRenderableMask(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
