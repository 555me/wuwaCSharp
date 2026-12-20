using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBuildingGridSystem.KuroBuildingGridRaycastResult")]
[UnrealStructLayout(96, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FKuroBuildingGridRaycastResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBuildingGridSystem.KuroBuildingGridRaycastResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Grid;

	internal static int __PropertyOffset_Target;

	internal static int __PropertyOffset_RaycastTarget;

	internal static int __PropertyOffset_DegreeAlongNormal;

	internal static int __PropertyOffset_Coords;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Normal;

	internal static int __PropertyOffset_Rotation;

	public unsafe TWeakObjectPtr<AKuroBuildingGrid> Grid
	{
		get
		{
			return *(TWeakObjectPtr<AKuroBuildingGrid>*)(NativePtr + __PropertyOffset_Grid);
		}
		set
		{
			*(TWeakObjectPtr<AKuroBuildingGrid>*)(NativePtr + __PropertyOffset_Grid) = value;
		}
	}

	public unsafe TWeakObjectPtr<UObject> Target
	{
		get
		{
			return *(TWeakObjectPtr<UObject>*)(NativePtr + __PropertyOffset_Target);
		}
		set
		{
			*(TWeakObjectPtr<UObject>*)(NativePtr + __PropertyOffset_Target) = value;
		}
	}

	public unsafe TWeakObjectPtr<UObject> RaycastTarget
	{
		get
		{
			return *(TWeakObjectPtr<UObject>*)(NativePtr + __PropertyOffset_RaycastTarget);
		}
		set
		{
			*(TWeakObjectPtr<UObject>*)(NativePtr + __PropertyOffset_RaycastTarget) = value;
		}
	}

	public unsafe float DegreeAlongNormal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DegreeAlongNormal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DegreeAlongNormal) = value;
		}
	}

	public unsafe FKuroBuildingGridCellVector Coords
	{
		get
		{
			return *(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_Coords);
		}
		set
		{
			*(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_Coords) = value;
		}
	}

	public unsafe FVectorDouble Location
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FVector Normal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Normal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Normal) = value;
		}
	}

	public unsafe FQuat Rotation
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBuildingGridSystem.KuroBuildingGridRaycastResult", ref _ScriptStructPtr);
	}

	public FKuroBuildingGridRaycastResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBuildingGridRaycastResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBuildingGridRaycastResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBuildingGridRaycastResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBuildingGridRaycastResult(Pointer, MemoryOwner);
	}
}
