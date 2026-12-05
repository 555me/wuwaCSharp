using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBuildingGridSystem.KuroBuildingGridSubsystem")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroBuildingGridSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __K2_RaycastGrid_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public FVectorDouble Start;

		[FieldOffset(32)]
		public FVectorDouble End;

		[FieldOffset(64)]
		public byte OutResult;

		[FieldOffset(160)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 160)]
	protected ref struct __K2_ProjectPointToGrid_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public FVectorDouble InPoint;

		[FieldOffset(32)]
		public FVector InNormal;

		[FieldOffset(48)]
		public byte OutResult;

		[FieldOffset(144)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __K2_ForEachIntersectingCell_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public FVectorDouble InPoint;

		[FieldOffset(32)]
		public double InRadius;

		[FieldOffset(40)]
		public bool UseDirMask;

		[FieldOffset(44)]
		public int DirMask;

		[FieldOffset(48)]
		public byte Func;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __K2_FindBuildingGrid_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public FString InGuidString;

		[FieldOffset(24)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetGridCellSize_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	public new const string __ObjectPath = "/Script/KuroBuildingGridSystem.KuroBuildingGridSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __K2_RaycastGrid_NativeFunctionPtr;

	private static nint __K2_ProjectPointToGrid_NativeFunctionPtr;

	private static nint __K2_ForEachIntersectingCell_NativeFunctionPtr;

	private static nint __K2_FindBuildingGrid_NativeFunctionPtr;

	private static nint __GetGridCellSize_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static bool K2_RaycastGrid(UObject? WorldContextObject, in FVectorDouble Start, in FVectorDouble End, ref FKuroBuildingGridRaycastResult? OutResult)
	{
		__K2_RaycastGrid_FunctionParams* ptr = (__K2_RaycastGrid_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_RaycastGrid_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->Start = Start;
		ptr->End = End;
		if (OutResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBuildingGridRaycastResult.StaticStruct(), (nint)(&ptr->OutResult), OutResult.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __K2_RaycastGrid_NativeFunctionPtr, ptr);
		if (OutResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBuildingGridRaycastResult.StaticStruct(), OutResult.NativePtr, (nint)(&ptr->OutResult));
		}
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool K2_ProjectPointToGrid(UObject? WorldContextObject, in FVectorDouble InPoint, in FVector InNormal, ref FKuroBuildingGridRaycastResult? OutResult)
	{
		__K2_ProjectPointToGrid_FunctionParams* ptr = (__K2_ProjectPointToGrid_FunctionParams*)(((long)stackalloc byte[175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_ProjectPointToGrid_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->InPoint = InPoint;
		ptr->InNormal = InNormal;
		if (OutResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBuildingGridRaycastResult.StaticStruct(), (nint)(&ptr->OutResult), OutResult.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __K2_ProjectPointToGrid_NativeFunctionPtr, ptr);
		if (OutResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBuildingGridRaycastResult.StaticStruct(), OutResult.NativePtr, (nint)(&ptr->OutResult));
		}
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void K2_ForEachIntersectingCell(UObject? WorldContextObject, in FVectorDouble InPoint, in double InRadius, bool UseDirMask, int DirMask, FKuroBuildingGridIntersectingCellDelegate? Func)
	{
		__K2_ForEachIntersectingCell_FunctionParams* ptr = (__K2_ForEachIntersectingCell_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_ForEachIntersectingCell_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->InPoint = InPoint;
		ptr->InRadius = InRadius;
		ptr->UseDirMask = UseDirMask;
		ptr->DirMask = DirMask;
		FScriptDelegate.NativeCopy((nint)(&ptr->Func), Func?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __K2_ForEachIntersectingCell_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__K2_ForEachIntersectingCell_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static AKuroBuildingGrid? K2_FindBuildingGrid(UObject? WorldContextObject, string InGuidString)
	{
		__K2_FindBuildingGrid_FunctionParams* ptr = (__K2_FindBuildingGrid_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_FindBuildingGrid_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		FString.CopyFrom(&ptr->InGuidString, InGuidString);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __K2_FindBuildingGrid_NativeFunctionPtr, ptr);
		AKuroBuildingGrid? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroBuildingGrid>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__K2_FindBuildingGrid_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe static float GetGridCellSize()
	{
		__GetGridCellSize_FunctionParams* ptr = (__GetGridCellSize_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGridCellSize_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetGridCellSize_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroBuildingGridSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBuildingGridSystem.KuroBuildingGridSubsystem");
	}

	protected UKuroBuildingGridSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
