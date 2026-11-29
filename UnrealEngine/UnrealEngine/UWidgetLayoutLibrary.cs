using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.WidgetLayoutLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UWidgetLayoutLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.WidgetLayoutLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWidgetLayoutLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWidgetLayoutLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UCanvasPanelSlot? SlotAsCanvasSlot(UWidget? Widget)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCanvasPanelSlot>(__SlotAsCanvasSlot_Internal(Widget?.NativePtr ?? IntPtr.Zero));
	}

	public static void RemoveAllWidgets(UObject? WorldContextObject)
	{
		__RemoveAllWidgets_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool ProjectWorldLocationToWidgetPosition(APlayerController? PlayerController, FVector WorldLocation, ref FVector2D ScreenPosition, bool bPlayerViewportRelative)
	{
		fixed (FVector2D* ptr = &ScreenPosition)
		{
			void* ptr2 = ptr;
			return __ProjectWorldLocationToWidgetPosition_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, WorldLocation, ref ScreenPosition, bPlayerViewportRelative);
		}
	}

	public static FVector2D GetViewportSize(UObject? WorldContextObject)
	{
		return __GetViewportSize_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static float GetViewportScale(UObject? WorldContextObject)
	{
		return __GetViewportScale_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool GetMousePositionScaledByDPI(APlayerController? Player, ref float LocationX, ref float LocationY)
	{
		fixed (float* ptr = &LocationX)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &LocationY)
			{
				void* ptr4 = ptr3;
				return __GetMousePositionScaledByDPI_Internal(Player?.NativePtr ?? IntPtr.Zero, ref LocationX, ref LocationY);
			}
		}
	}

	public static FVector2D GetMousePositionOnViewport(UObject? WorldContextObject)
	{
		return __GetMousePositionOnViewport_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetMousePositionOnPlatform();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SlotAsCanvasSlot_Internal(nint Widget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAllWidgets_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ProjectWorldLocationToWidgetPosition_Internal(nint PlayerController, FVector WorldLocation, ref FVector2D ScreenPosition, bool bPlayerViewportRelative);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetViewportSize_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetViewportScale_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetMousePositionScaledByDPI_Internal(nint Player, ref float LocationX, ref float LocationY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetMousePositionOnViewport_Internal(nint WorldContextObject);

	static UWidgetLayoutLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.WidgetLayoutLibrary");
	}

	protected UWidgetLayoutLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
