using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.TextLayoutWidget")]
[UnrealStructLayout(688, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 688)]
public abstract class UTextLayoutWidget : UWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.TextLayoutWidget";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AutoWrapText;

	internal static byte __PropertyMask_AutoWrapText;

	internal static int __PropertyOffset_WrapTextAt;

	internal static int __PropertyOffset_Margin;

	internal static int __PropertyOffset_LineHeightPercentage;

	public unsafe bool AutoWrapText
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AutoWrapText) & __PropertyMask_AutoWrapText) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AutoWrapText) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AutoWrapText) & ~__PropertyMask_AutoWrapText) | (value ? __PropertyMask_AutoWrapText : 0));
		}
	}

	public unsafe float WrapTextAt
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WrapTextAt);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WrapTextAt) = value;
		}
	}

	public unsafe FMargin Margin
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_Margin);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_Margin) = value;
		}
	}

	public unsafe float LineHeightPercentage
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LineHeightPercentage);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LineHeightPercentage) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UTextLayoutWidget()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.TextLayoutWidget");
	}

	protected UTextLayoutWidget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UTextLayoutWidget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
