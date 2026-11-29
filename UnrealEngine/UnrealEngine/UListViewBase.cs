#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.ListViewBase")]
[UnrealStructLayout(936, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 936)]
public abstract class UListViewBase : UWidget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.ListViewBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EntryWidgetClass;

	internal static int __PropertyOffset_WheelScrollMultiplier;

	internal static int __PropertyOffset_bEnableScrollAnimation;

	internal static int __PropertyOffset_bEnableFixedLineOffset;

	internal static int __PropertyOffset_FixedLineScrollOffset;

	internal static int __PropertyOffset_BP_OnEntryGenerated;

	private FOnListEntryGeneratedDynamic? _BP_OnEntryGenerated;

	internal static int __PropertyOffset_BP_OnEntryReleased;

	private FOnListEntryReleasedDynamic? _BP_OnEntryReleased;

	public unsafe TSubclassOf<UUserWidget> EntryWidgetClass
	{
		get
		{
			return *(TSubclassOf<UUserWidget>*)(NativePtr + __PropertyOffset_EntryWidgetClass);
		}
		set
		{
			*(TSubclassOf<UUserWidget>*)(NativePtr + __PropertyOffset_EntryWidgetClass) = value;
		}
	}

	public unsafe float WheelScrollMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WheelScrollMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WheelScrollMultiplier) = value;
		}
	}

	public unsafe bool bEnableScrollAnimation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableScrollAnimation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableScrollAnimation) = value;
		}
	}

	public unsafe bool bEnableFixedLineOffset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableFixedLineOffset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableFixedLineOffset) = value;
		}
	}

	public unsafe float FixedLineScrollOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FixedLineScrollOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FixedLineScrollOffset) = value;
		}
	}

	public FOnListEntryGeneratedDynamic BP_OnEntryGenerated
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnEntryGenerated ?? (_BP_OnEntryGenerated = new FOnListEntryGeneratedDynamic(NativePtr + __PropertyOffset_BP_OnEntryGenerated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnEntryGenerated, value?.NativePtr ?? 0);
		}
	}

	public FOnListEntryReleasedDynamic BP_OnEntryReleased
	{
		get
		{
			FastCheckIsValid();
			return _BP_OnEntryReleased ?? (_BP_OnEntryReleased = new FOnListEntryReleasedDynamic(NativePtr + __PropertyOffset_BP_OnEntryReleased, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BP_OnEntryReleased, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetWheelScrollMultiplier(float NewWheelScrollMultiplier)
	{
		__SetWheelScrollMultiplier_Internal(NativePtr, NewWheelScrollMultiplier);
	}

	public void SetScrollOffset(float InScrollOffset)
	{
		__SetScrollOffset_Internal(NativePtr, InScrollOffset);
	}

	public void SetScrollbarVisibility(ESlateVisibility InVisibility)
	{
		__SetScrollbarVisibility_Internal(NativePtr, InVisibility);
	}

	public void ScrollToTop()
	{
		__ScrollToTop_Internal(NativePtr);
	}

	public void ScrollToBottom()
	{
		__ScrollToBottom_Internal(NativePtr);
	}

	public void RequestRefresh()
	{
		__RequestRefresh_Internal(NativePtr);
	}

	public void RegenerateAllEntries()
	{
		__RegenerateAllEntries_Internal(NativePtr);
	}

	public TArray<UUserWidget> GetDisplayedEntryWidgets()
	{
		return new TArray<UUserWidget>(__GetDisplayedEntryWidgets_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWheelScrollMultiplier_Internal(nint @this, float NewWheelScrollMultiplier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollOffset_Internal(nint @this, float InScrollOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollbarVisibility_Internal(nint @this, ESlateVisibility InVisibility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToTop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToBottom_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestRefresh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegenerateAllEntries_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDisplayedEntryWidgets_Internal(nint @this);

	static UListViewBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.ListViewBase");
	}

	protected UListViewBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UListViewBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
