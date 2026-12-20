#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.RoadwayCreateParam")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FRoadwayCreateParam : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.RoadwayCreateParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_Rotator;

	internal static int __PropertyOffset_SplineData;

	private TArray<FSplinePoint>? _SplineData;

	internal static int __PropertyOffset_RoadwayId;

	internal static int __PropertyOffset_RoadwayWidth;

	internal static int __PropertyOffset_bAffectTerrain;

	internal static int __PropertyOffset_OpposingRoadId;

	internal static int __PropertyOffset_LastRoadId;

	internal static int __PropertyOffset_NextRoadId;

	internal static int __PropertyOffset_PavedRoadConfig;

	internal static int __PropertyOffset_IntersectCells;

	private TArray<FVector>? _IntersectCells;

	public unsafe FVector Position
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public unsafe FRotator Rotator
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotator);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotator) = value;
		}
	}

	public TArray<FSplinePoint> SplineData
	{
		get
		{
			FastCheckIsValid();
			return _SplineData ?? (_SplineData = new TArray<FSplinePoint>(NativePtr + __PropertyOffset_SplineData, MemoryOwner ?? this));
		}
		set
		{
			SplineData.CopyAssign(value);
		}
	}

	public unsafe int RoadwayId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RoadwayId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RoadwayId) = value;
		}
	}

	public unsafe int RoadwayWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RoadwayWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RoadwayWidth) = value;
		}
	}

	public unsafe bool bAffectTerrain
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAffectTerrain);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAffectTerrain) = value;
		}
	}

	public unsafe int OpposingRoadId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OpposingRoadId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OpposingRoadId) = value;
		}
	}

	public unsafe int LastRoadId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastRoadId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastRoadId) = value;
		}
	}

	public unsafe int NextRoadId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NextRoadId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NextRoadId) = value;
		}
	}

	public unsafe int PavedRoadConfig
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PavedRoadConfig);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PavedRoadConfig) = value;
		}
	}

	public TArray<FVector> IntersectCells
	{
		get
		{
			FastCheckIsValid();
			return _IntersectCells ?? (_IntersectCells = new TArray<FVector>(NativePtr + __PropertyOffset_IntersectCells, MemoryOwner ?? this));
		}
		set
		{
			IntersectCells.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.RoadwayCreateParam", ref _ScriptStructPtr);
	}

	public FRoadwayCreateParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FRoadwayCreateParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRoadwayCreateParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FRoadwayCreateParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FRoadwayCreateParam(Pointer, MemoryOwner);
	}
}
