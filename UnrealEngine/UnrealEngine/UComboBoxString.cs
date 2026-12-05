#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.ComboBoxString")]
[UnrealStructLayout(4576, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4576)]
public class UComboBoxString : UWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.ComboBoxString";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnSelectionChangedEvent__DelegateSignature_NativeFunctionPtr;

	public static nint __OnOpeningEvent__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_DefaultOptions;

	private TArray<string>? _DefaultOptions;

	internal static int __PropertyOffset_SelectedOption;

	internal static int __PropertyOffset_ContentPadding;

	internal static int __PropertyOffset_MaxListHeight;

	internal static int __PropertyOffset_HasDownArrow;

	internal static int __PropertyOffset_EnableGamepadNavigationMode;

	internal static int __PropertyOffset_Font;

	private FSlateFontInfo? _Font;

	internal static int __PropertyOffset_ForegroundColor;

	private FSlateColor? _ForegroundColor;

	internal static int __PropertyOffset_bIsFocusable;

	internal static int __PropertyOffset_OnGenerateWidgetEvent;

	private FGenerateWidgetForString? _OnGenerateWidgetEvent;

	internal static int __PropertyOffset_OnOpening;

	private FOnOpeningEvent? _OnOpening;

	public TArray<string> DefaultOptions
	{
		get
		{
			FastCheckIsValid();
			return _DefaultOptions ?? (_DefaultOptions = new TArray<string>(NativePtr + __PropertyOffset_DefaultOptions, this));
		}
		set
		{
			DefaultOptions.CopyAssign(value);
		}
	}

	public unsafe string SelectedOption
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SelectedOption));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SelectedOption), value);
		}
	}

	public unsafe FMargin ContentPadding
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_ContentPadding);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_ContentPadding) = value;
		}
	}

	public unsafe float MaxListHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxListHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxListHeight) = value;
		}
	}

	public unsafe bool HasDownArrow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasDownArrow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasDownArrow) = value;
		}
	}

	public unsafe bool EnableGamepadNavigationMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableGamepadNavigationMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableGamepadNavigationMode) = value;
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

	public FSlateColor ForegroundColor
	{
		get
		{
			FastCheckIsValid();
			return _ForegroundColor ?? (_ForegroundColor = new FSlateColor(NativePtr + __PropertyOffset_ForegroundColor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSlateColor.StaticStruct(), NativePtr + __PropertyOffset_ForegroundColor, value.NativePtr);
		}
	}

	public unsafe bool bIsFocusable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsFocusable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsFocusable) = value;
		}
	}

	public FGenerateWidgetForString OnGenerateWidgetEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnGenerateWidgetEvent ?? (_OnGenerateWidgetEvent = new FGenerateWidgetForString(NativePtr + __PropertyOffset_OnGenerateWidgetEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGenerateWidgetEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnOpeningEvent OnOpening
	{
		get
		{
			FastCheckIsValid();
			return _OnOpening ?? (_OnOpening = new FOnOpeningEvent(NativePtr + __PropertyOffset_OnOpening, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnOpening, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UComboBoxString()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UComboBoxString(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetSelectedOption(string Option)
	{
		FString Option2 = FString.AllocTemp(Option);
		__SetSelectedOption_Internal(NativePtr, in Option2);
		FString.NativeDestruct(&Option2);
	}

	public void SetSelectedIndex(int Index)
	{
		__SetSelectedIndex_Internal(NativePtr, Index);
	}

	public unsafe bool RemoveOption(string Option)
	{
		FString Option2 = FString.AllocTemp(Option);
		bool result = __RemoveOption_Internal(NativePtr, in Option2);
		FString.NativeDestruct(&Option2);
		return result;
	}

	public void RefreshOptions()
	{
		__RefreshOptions_Internal(NativePtr);
	}

	public bool IsOpen()
	{
		return __IsOpen_Internal(NativePtr);
	}

	public unsafe string GetSelectedOption()
	{
		return FString.ToStringAndDeleteNativePtr(__GetSelectedOption_Internal(NativePtr));
	}

	public int GetSelectedIndex()
	{
		return __GetSelectedIndex_Internal(NativePtr);
	}

	public int GetOptionCount()
	{
		return __GetOptionCount_Internal(NativePtr);
	}

	public unsafe string GetOptionAtIndex(int Index)
	{
		return FString.ToStringAndDeleteNativePtr(__GetOptionAtIndex_Internal(NativePtr, Index));
	}

	public unsafe int FindOptionIndex(string Option)
	{
		FString Option2 = FString.AllocTemp(Option);
		int result = __FindOptionIndex_Internal(NativePtr, in Option2);
		FString.NativeDestruct(&Option2);
		return result;
	}

	public void ClearSelection()
	{
		__ClearSelection_Internal(NativePtr);
	}

	public void ClearOptions()
	{
		__ClearOptions_Internal(NativePtr);
	}

	public unsafe void AddOption(string Option)
	{
		FString Option2 = FString.AllocTemp(Option);
		__AddOption_Internal(NativePtr, in Option2);
		FString.NativeDestruct(&Option2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectedOption_Internal(nint @this, in FString Option);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectedIndex_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveOption_Internal(nint @this, in FString Option);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshOptions_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsOpen_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSelectedOption_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetSelectedIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetOptionCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetOptionAtIndex_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __FindOptionIndex_Internal(nint @this, in FString Option);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearSelection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearOptions_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddOption_Internal(nint @this, in FString Option);

	static UComboBoxString()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.ComboBoxString");
	}

	protected UComboBoxString(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
