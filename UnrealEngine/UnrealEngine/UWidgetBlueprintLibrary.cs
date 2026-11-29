using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.WidgetBlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UWidgetBlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.WidgetBlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnGameWindowCloseButtonClickedDelegate__DelegateSignature_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWidgetBlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWidgetBlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetWindowTitleBarOnCloseClickedDelegate(FOnGameWindowCloseButtonClickedDelegate? Delegate)
	{
		__SetWindowTitleBarOnCloseClickedDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetWindowTitleBarCloseButtonActive(bool bActive);

	public static void SetInputMode_UIOnly(APlayerController? Target, UWidget? InWidgetToFocus = null, bool bLockMouseToViewport = false)
	{
		__SetInputMode_UIOnly_Internal(Target?.NativePtr ?? IntPtr.Zero, InWidgetToFocus?.NativePtr ?? IntPtr.Zero, bLockMouseToViewport);
	}

	public static void SetInputMode_GameOnly(APlayerController? PlayerController)
	{
		__SetInputMode_GameOnly_Internal(PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetInputMode_GameAndUI(APlayerController? Target, UWidget? InWidgetToFocus = null, bool bLockMouseToViewport = false, bool bHideCursorDuringCapture = true)
	{
		__SetInputMode_GameAndUI_Internal(Target?.NativePtr ?? IntPtr.Zero, InWidgetToFocus?.NativePtr ?? IntPtr.Zero, bLockMouseToViewport, bHideCursorDuringCapture);
	}

	public static bool SetHardwareCursor(UObject? WorldContextObject, EMouseCursor CursorShape, FName CursorName, FVector2D HotSpot)
	{
		return __SetHardwareCursor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, CursorShape, CursorName, HotSpot);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetFocusToGameViewport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RestorePreviousWindowTitleBarState();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDragDropping();

	public unsafe static void GetSafeZonePadding(UObject? WorldContextObject, ref FVector4 SafePadding, ref FVector2D SafePaddingScale, ref FVector4 SpillOverPadding)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = SafePadding;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = SpillOverPadding;
		fixed (FVector2D* ptr = &SafePaddingScale)
		{
			void* ptr2 = ptr;
			__GetSafeZonePadding_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref reference, ref SafePaddingScale, ref reference2);
			SafePadding = reference;
			SpillOverPadding = reference2;
		}
	}

	public static void GetAllWidgetsWithInterface(UObject? WorldContextObject, ref TArray<UUserWidget>? FoundWidgets, UClassStackOnlyPtr Interface, bool TopLevelOnly)
	{
		__GetAllWidgetsWithInterface_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (FoundWidgets ?? new TArray<UUserWidget>()).NativePtr, Interface._NativePtr, TopLevelOnly);
	}

	public static void GetAllWidgetsOfClass(UObject? WorldContextObject, ref TArray<UUserWidget>? FoundWidgets, TSubclassOf<UUserWidget> WidgetClass, bool TopLevelOnly = true)
	{
		__GetAllWidgetsOfClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (FoundWidgets ?? new TArray<UUserWidget>()).NativePtr, WidgetClass._NativePtr, TopLevelOnly);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DismissAllMenus();

	public static UUserWidget? Create(UObject? WorldContextObject, TSubclassOf<UUserWidget> WidgetType, APlayerController? OwningPlayer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUserWidget>(__Create_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, WidgetType._NativePtr, OwningPlayer?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CancelDragDrop();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWindowTitleBarOnCloseClickedDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInputMode_UIOnly_Internal(nint Target, nint InWidgetToFocus, bool bLockMouseToViewport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInputMode_GameOnly_Internal(nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInputMode_GameAndUI_Internal(nint Target, nint InWidgetToFocus, bool bLockMouseToViewport, bool bHideCursorDuringCapture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetHardwareCursor_Internal(nint WorldContextObject, TEnumAsByte<EMouseCursor> CursorShape, FName CursorName, FVector2D HotSpot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSafeZonePadding_Internal(nint WorldContextObject, ref FVector4 SafePadding, ref FVector2D SafePaddingScale, ref FVector4 SpillOverPadding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllWidgetsWithInterface_Internal(nint WorldContextObject, nint FoundWidgets, nint Interface, bool TopLevelOnly);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllWidgetsOfClass_Internal(nint WorldContextObject, nint FoundWidgets, nint WidgetClass, bool TopLevelOnly);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Create_Internal(nint WorldContextObject, nint WidgetType, nint OwningPlayer);

	static UWidgetBlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.WidgetBlueprintLibrary");
	}

	protected UWidgetBlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
