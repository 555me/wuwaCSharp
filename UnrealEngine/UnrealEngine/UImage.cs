#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.Image")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class UImage : UWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.Image";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ColorAndOpacity;

	internal static int __PropertyOffset_ColorAndOpacityDelegate;

	private FGetLinearColor? _ColorAndOpacityDelegate;

	internal static int __PropertyOffset_bFlipForRightToLeftFlowDirection;

	public unsafe FLinearColor ColorAndOpacity
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ColorAndOpacity);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ColorAndOpacity) = value;
		}
	}

	public FGetLinearColor ColorAndOpacityDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ColorAndOpacityDelegate ?? (_ColorAndOpacityDelegate = new FGetLinearColor(NativePtr + __PropertyOffset_ColorAndOpacityDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ColorAndOpacityDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bFlipForRightToLeftFlowDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFlipForRightToLeftFlowDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFlipForRightToLeftFlowDirection) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UImage()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UImage(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetOpacity(float InOpacity)
	{
		__SetOpacity_Internal(NativePtr, InOpacity);
	}

	public void SetColorAndOpacity(FLinearColor InColorAndOpacity)
	{
		__SetColorAndOpacity_Internal(NativePtr, InColorAndOpacity);
	}

	public void SetBrushTintColor(FSlateColor? TintColor)
	{
		__SetBrushTintColor_Internal(NativePtr, (TintColor ?? new FSlateColor()).NativePtr);
	}

	public void SetBrushSize(FVector2D DesiredSize)
	{
		__SetBrushSize_Internal(NativePtr, DesiredSize);
	}

	public void SetBrushResourceObject(UObject? ResourceObject)
	{
		__SetBrushResourceObject_Internal(NativePtr, ResourceObject?.NativePtr ?? IntPtr.Zero);
	}

	public void SetBrushFromTexture(UTexture2D? Texture, bool bMatchSize = false)
	{
		__SetBrushFromTexture_Internal(NativePtr, Texture?.NativePtr ?? IntPtr.Zero, bMatchSize);
	}

	public void SetBrushFromSoftTexture(TSoftObjectPtr<UTexture2D> SoftTexture, bool bMatchSize = false)
	{
		__SetBrushFromSoftTexture_Internal(NativePtr, (SoftTexture ?? new TSoftObjectPtr<UTexture2D>()).NativePtr, bMatchSize);
	}

	public void SetBrushFromSoftMaterial(TSoftObjectPtr<UMaterialInterface> SoftMaterial)
	{
		__SetBrushFromSoftMaterial_Internal(NativePtr, (SoftMaterial ?? new TSoftObjectPtr<UMaterialInterface>()).NativePtr);
	}

	public void SetBrushFromMaterial(UMaterialInterface? Material)
	{
		__SetBrushFromMaterial_Internal(NativePtr, Material?.NativePtr ?? IntPtr.Zero);
	}

	public UMaterialInstanceDynamic? GetDynamicMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__GetDynamicMaterial_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOpacity_Internal(nint @this, float InOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorAndOpacity_Internal(nint @this, FLinearColor InColorAndOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushTintColor_Internal(nint @this, nint TintColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushSize_Internal(nint @this, FVector2D DesiredSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushResourceObject_Internal(nint @this, nint ResourceObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushFromTexture_Internal(nint @this, nint Texture, bool bMatchSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushFromSoftTexture_Internal(nint @this, nint SoftTexture, bool bMatchSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushFromSoftMaterial_Internal(nint @this, nint SoftMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrushFromMaterial_Internal(nint @this, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDynamicMaterial_Internal(nint @this);

	static UImage()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.Image");
	}

	protected UImage(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
