#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBuildingGridSystem.KuroBuildingGrid")]
[UnrealStructLayout(1456, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1456)]
public class AKuroBuildingGrid : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBuildingGridSystem.KuroBuildingGrid";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RenderingComp;

	internal static int __PropertyOffset_GridSize;

	internal static int __PropertyOffset_BlockCoords;

	private TArray<FKuroBuildingGridCellVector>? _BlockCoords;

	internal static int __PropertyOffset_BuildingGridSpawnGuid;

	public unsafe UPrimitiveComponent? RenderingComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_RenderingComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderingComp), value);
		}
	}

	public unsafe FKuroBuildingGridCellVector GridSize
	{
		get
		{
			return *(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_GridSize);
		}
		set
		{
			*(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_GridSize) = value;
		}
	}

	public TArray<FKuroBuildingGridCellVector> BlockCoords
	{
		get
		{
			FastCheckIsValid();
			return _BlockCoords ?? (_BlockCoords = new TArray<FKuroBuildingGridCellVector>(NativePtr + __PropertyOffset_BlockCoords, this));
		}
		set
		{
			BlockCoords.CopyAssign(value);
		}
	}

	public unsafe FGuid BuildingGridSpawnGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_BuildingGridSpawnGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_BuildingGridSpawnGuid) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroBuildingGrid()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroBuildingGrid(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool UnoccupyTarget(UObject? InTarget)
	{
		return __UnoccupyTarget_Internal(NativePtr, InTarget?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe bool OccupyTarget(in FKuroBuildingGridCellVector InCoords, UObject? InTarget, in float DegreeAlongNormal)
	{
		fixed (float* ptr = &DegreeAlongNormal)
		{
			void* ptr2 = ptr;
			return __OccupyTarget_Internal(NativePtr, in InCoords, InTarget?.NativePtr ?? IntPtr.Zero, in DegreeAlongNormal);
		}
	}

	public FVectorDouble GetPosition(in FKuroBuildingGridCellVector InSize, in FKuroBuildingGridCellVector InCoords)
	{
		return __GetPosition_Internal(NativePtr, in InSize, in InCoords);
	}

	public unsafe bool GetCellIndex(in FKuroBuildingGridCellVector InCoords, ref int OutIndex)
	{
		fixed (int* ptr = &OutIndex)
		{
			void* ptr2 = ptr;
			return __GetCellIndex_Internal(NativePtr, in InCoords, ref OutIndex);
		}
	}

	public unsafe string GetBuildingGridGuidString()
	{
		return FString.ToStringAndDeleteNativePtr(__GetBuildingGridGuidString_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UnoccupyTarget_Internal(nint @this, nint InTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OccupyTarget_Internal(nint @this, in FKuroBuildingGridCellVector InCoords, nint InTarget, in float DegreeAlongNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __GetPosition_Internal(nint @this, in FKuroBuildingGridCellVector InSize, in FKuroBuildingGridCellVector InCoords);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCellIndex_Internal(nint @this, in FKuroBuildingGridCellVector InCoords, ref int OutIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetBuildingGridGuidString_Internal(nint @this);

	static AKuroBuildingGrid()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBuildingGridSystem.KuroBuildingGrid");
	}

	protected AKuroBuildingGrid(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
