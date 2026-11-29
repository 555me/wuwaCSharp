using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBuildingGridSystem.KuroBuildingGridSubsystem")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroBuildingGridSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBuildingGridSystem.KuroBuildingGridSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBuildingGridSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBuildingGridSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool K2_RaycastGrid(UObject? WorldContextObject, in FVectorDouble Start, in FVectorDouble End, ref FKuroBuildingGridRaycastResult? OutResult)
	{
		return __K2_RaycastGrid_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Start, in End, (OutResult ?? new FKuroBuildingGridRaycastResult()).NativePtr);
	}

	public static bool K2_ProjectPointToGrid(UObject? WorldContextObject, in FVectorDouble InPoint, in FVector InNormal, ref FKuroBuildingGridRaycastResult? OutResult)
	{
		return __K2_ProjectPointToGrid_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InPoint, in InNormal, (OutResult ?? new FKuroBuildingGridRaycastResult()).NativePtr);
	}

	public unsafe static void K2_ForEachIntersectingCell(UObject? WorldContextObject, in FVectorDouble InPoint, in double InRadius, bool UseDirMask, int DirMask, FKuroBuildingGridIntersectingCellDelegate? Func)
	{
		fixed (double* ptr = &InRadius)
		{
			void* ptr2 = ptr;
			__K2_ForEachIntersectingCell_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InPoint, in InRadius, UseDirMask, DirMask, Func?.NativePtr ?? 0);
		}
	}

	public unsafe static AKuroBuildingGrid? K2_FindBuildingGrid(UObject? WorldContextObject, string InGuidString)
	{
		FString InGuidString2 = FString.AllocTemp(InGuidString);
		AKuroBuildingGrid? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroBuildingGrid>(__K2_FindBuildingGrid_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InGuidString2));
		FString.NativeDestruct(&InGuidString2);
		return orCreateUObjectByNativePointer;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetGridCellSize();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_RaycastGrid_Internal(nint WorldContextObject, in FVectorDouble Start, in FVectorDouble End, nint OutResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_ProjectPointToGrid_Internal(nint WorldContextObject, in FVectorDouble InPoint, in FVector InNormal, nint OutResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ForEachIntersectingCell_Internal(nint WorldContextObject, in FVectorDouble InPoint, in double InRadius, bool UseDirMask, int DirMask, nint Func);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_FindBuildingGrid_Internal(nint WorldContextObject, in FString InGuidString);

	static UKuroBuildingGridSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBuildingGridSystem.KuroBuildingGridSubsystem");
	}

	protected UKuroBuildingGridSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
