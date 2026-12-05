#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TextRenderComponent")]
[UnrealStructLayout(1648, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1648)]
public class UTextRenderComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TextRenderComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Text;

	private FText? _Text;

	internal static int __PropertyOffset_TextMaterial;

	internal static int __PropertyOffset_HorizontalAlignment;

	internal static int __PropertyOffset_TextRenderColor;

	internal static int __PropertyOffset_XScale;

	internal static int __PropertyOffset_YScale;

	internal static int __PropertyOffset_WorldSize;

	internal static int __PropertyOffset_InvDefaultSize;

	internal static int __PropertyOffset_HorizSpacingAdjust;

	internal static int __PropertyOffset_VertSpacingAdjust;

	internal static int __PropertyOffset_bAlwaysRenderAsText;

	internal static byte __PropertyMask_bAlwaysRenderAsText;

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

	public unsafe UMaterialInterface? TextMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_TextMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TextMaterial), value);
		}
	}

	public unsafe TEnumAsByte<EHorizTextAligment> HorizontalAlignment
	{
		get
		{
			return *(TEnumAsByte<EHorizTextAligment>*)(NativePtr + __PropertyOffset_HorizontalAlignment);
		}
		set
		{
			*(TEnumAsByte<EHorizTextAligment>*)(NativePtr + __PropertyOffset_HorizontalAlignment) = value;
		}
	}

	public unsafe FColor TextRenderColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_TextRenderColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_TextRenderColor) = value;
		}
	}

	public unsafe float XScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_XScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_XScale) = value;
		}
	}

	public unsafe float YScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_YScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_YScale) = value;
		}
	}

	public unsafe float WorldSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WorldSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WorldSize) = value;
		}
	}

	public unsafe float InvDefaultSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InvDefaultSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InvDefaultSize) = value;
		}
	}

	public unsafe float HorizSpacingAdjust
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HorizSpacingAdjust);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HorizSpacingAdjust) = value;
		}
	}

	public unsafe float VertSpacingAdjust
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VertSpacingAdjust);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VertSpacingAdjust) = value;
		}
	}

	public unsafe bool bAlwaysRenderAsText
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlwaysRenderAsText) & __PropertyMask_bAlwaysRenderAsText) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlwaysRenderAsText) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlwaysRenderAsText) & ~__PropertyMask_bAlwaysRenderAsText) | (value ? __PropertyMask_bAlwaysRenderAsText : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTextRenderComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTextRenderComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetYScale(float Value)
	{
		__SetYScale_Internal(NativePtr, Value);
	}

	public void SetXScale(float Value)
	{
		__SetXScale_Internal(NativePtr, Value);
	}

	public void SetWorldSize(float Value)
	{
		__SetWorldSize_Internal(NativePtr, Value);
	}

	public void SetVertSpacingAdjust(float Value)
	{
		__SetVertSpacingAdjust_Internal(NativePtr, Value);
	}

	public void SetTextRenderColor(FColor Value)
	{
		__SetTextRenderColor_Internal(NativePtr, Value);
	}

	public void SetTextMaterial(UMaterialInterface? Material)
	{
		__SetTextMaterial_Internal(NativePtr, Material?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void SetText(string Value)
	{
		FString Value2 = FString.AllocTemp(Value);
		__SetText_Internal(NativePtr, in Value2);
		FString.NativeDestruct(&Value2);
	}

	public void SetHorizSpacingAdjust(float Value)
	{
		__SetHorizSpacingAdjust_Internal(NativePtr, Value);
	}

	public void SetHorizontalAlignment(EHorizTextAligment Value)
	{
		__SetHorizontalAlignment_Internal(NativePtr, Value);
	}

	public void K2_SetText(in FText Value)
	{
		__K2_SetText_Internal(NativePtr, Value?.NativePtr ?? IntPtr.Zero);
	}

	public FVector GetTextWorldSize()
	{
		return __GetTextWorldSize_Internal(NativePtr);
	}

	public FVector GetTextLocalSize()
	{
		return __GetTextLocalSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetYScale_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetXScale_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldSize_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVertSpacingAdjust_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextRenderColor_Internal(nint @this, FColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextMaterial_Internal(nint @this, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetText_Internal(nint @this, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHorizSpacingAdjust_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHorizontalAlignment_Internal(nint @this, TEnumAsByte<EHorizTextAligment> Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetText_Internal(nint @this, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetTextWorldSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetTextLocalSize_Internal(nint @this);

	static UTextRenderComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TextRenderComponent");
	}

	protected UTextRenderComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
