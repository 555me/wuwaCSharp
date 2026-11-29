#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.TextBlock")]
[UnrealStructLayout(1264, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1264)]
public class UTextBlock : UTextLayoutWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.TextBlock";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Text;

	private FText? _Text;

	internal static int __PropertyOffset_TextDelegate;

	private FGetText? _TextDelegate;

	internal static int __PropertyOffset_ColorAndOpacity;

	private FSlateColor? _ColorAndOpacity;

	internal static int __PropertyOffset_ColorAndOpacityDelegate;

	private FGetSlateColor? _ColorAndOpacityDelegate;

	internal static int __PropertyOffset_Font;

	private FSlateFontInfo? _Font;

	internal static int __PropertyOffset_ShadowOffset;

	internal static int __PropertyOffset_ShadowColorAndOpacity;

	internal static int __PropertyOffset_ShadowColorAndOpacityDelegate;

	private FGetLinearColor? _ShadowColorAndOpacityDelegate;

	internal static int __PropertyOffset_MinDesiredWidth;

	internal static int __PropertyOffset_bWrapWithInvalidationPanel;

	internal static int __PropertyOffset_bAutoWrapText_DEPRECATED;

	internal static int __PropertyOffset_bSimpleTextMode;

	public unsafe FText Text
	{
		get
		{
			FastCheckIsValid();
			return _Text ?? (_Text = new FText(NativePtr + __PropertyOffset_Text, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_Text), (void*)value.NativePtr);
		}
	}

	public FGetText TextDelegate
	{
		get
		{
			FastCheckIsValid();
			return _TextDelegate ?? (_TextDelegate = new FGetText(NativePtr + __PropertyOffset_TextDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_TextDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSlateColor ColorAndOpacity
	{
		get
		{
			FastCheckIsValid();
			return _ColorAndOpacity ?? (_ColorAndOpacity = new FSlateColor(NativePtr + __PropertyOffset_ColorAndOpacity, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSlateColor.StaticStruct(), NativePtr + __PropertyOffset_ColorAndOpacity, value.NativePtr);
		}
	}

	public FGetSlateColor ColorAndOpacityDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ColorAndOpacityDelegate ?? (_ColorAndOpacityDelegate = new FGetSlateColor(NativePtr + __PropertyOffset_ColorAndOpacityDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ColorAndOpacityDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSlateFontInfo Font
	{
		get
		{
			FastCheckIsValid();
			return _Font ?? (_Font = new FSlateFontInfo(NativePtr + __PropertyOffset_Font, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSlateFontInfo.StaticStruct(), NativePtr + __PropertyOffset_Font, value.NativePtr);
		}
	}

	public unsafe FVector2D ShadowOffset
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ShadowOffset);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ShadowOffset) = value;
		}
	}

	public unsafe FLinearColor ShadowColorAndOpacity
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ShadowColorAndOpacity);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ShadowColorAndOpacity) = value;
		}
	}

	public FGetLinearColor ShadowColorAndOpacityDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ShadowColorAndOpacityDelegate ?? (_ShadowColorAndOpacityDelegate = new FGetLinearColor(NativePtr + __PropertyOffset_ShadowColorAndOpacityDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ShadowColorAndOpacityDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe float MinDesiredWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinDesiredWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinDesiredWidth) = value;
		}
	}

	public unsafe bool bWrapWithInvalidationPanel
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWrapWithInvalidationPanel);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWrapWithInvalidationPanel) = value;
		}
	}

	public unsafe bool bAutoWrapText_DEPRECATED
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoWrapText_DEPRECATED);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoWrapText_DEPRECATED) = value;
		}
	}

	public unsafe bool bSimpleTextMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSimpleTextMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSimpleTextMode) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTextBlock()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTextBlock(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetText(FText InText)
	{
		__SetText_Internal(NativePtr, InText?.NativePtr ?? IntPtr.Zero);
	}

	public void SetShadowOffset(FVector2D InShadowOffset)
	{
		__SetShadowOffset_Internal(NativePtr, InShadowOffset);
	}

	public void SetShadowColorAndOpacity(FLinearColor InShadowColorAndOpacity)
	{
		__SetShadowColorAndOpacity_Internal(NativePtr, InShadowColorAndOpacity);
	}

	public void SetOpacity(float InOpacity)
	{
		__SetOpacity_Internal(NativePtr, InOpacity);
	}

	public void SetMinDesiredWidth(float InMinDesiredWidth)
	{
		__SetMinDesiredWidth_Internal(NativePtr, InMinDesiredWidth);
	}

	public void SetFont(FSlateFontInfo? InFontInfo)
	{
		__SetFont_Internal(NativePtr, (InFontInfo ?? new FSlateFontInfo()).NativePtr);
	}

	public void SetColorAndOpacity(FSlateColor? InColorAndOpacity)
	{
		__SetColorAndOpacity_Internal(NativePtr, (InColorAndOpacity ?? new FSlateColor()).NativePtr);
	}

	public void SetAutoWrapText(bool InAutoTextWrap)
	{
		__SetAutoWrapText_Internal(NativePtr, InAutoTextWrap);
	}

	public FText GetText()
	{
		return new FText(__GetText_Internal(NativePtr), null);
	}

	public UMaterialInstanceDynamic? GetDynamicOutlineMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__GetDynamicOutlineMaterial_Internal(NativePtr));
	}

	public UMaterialInstanceDynamic? GetDynamicFontMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__GetDynamicFontMaterial_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetText_Internal(nint @this, nint InText);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowOffset_Internal(nint @this, FVector2D InShadowOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowColorAndOpacity_Internal(nint @this, FLinearColor InShadowColorAndOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOpacity_Internal(nint @this, float InOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinDesiredWidth_Internal(nint @this, float InMinDesiredWidth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFont_Internal(nint @this, nint InFontInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorAndOpacity_Internal(nint @this, nint InColorAndOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoWrapText_Internal(nint @this, bool InAutoTextWrap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDynamicOutlineMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDynamicFontMaterial_Internal(nint @this);

	static UTextBlock()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.TextBlock");
	}

	protected UTextBlock(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
